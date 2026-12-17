#region License
/* 
 * Copyright (C) 1999-2026 John Källén.
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2, or (at your option)
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; see the file COPYING.  If not, write to
 * the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA.
 */
#endregion

using Reko.Core;
using Reko.Core.Analysis;
using Reko.Core.Code;
using Reko.Core.Collections;
using Reko.Core.Expressions;
using Reko.Core.Lib;
using Reko.Core.Services;
using Reko.Core.Types;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Reko.Analysis
{
    /// <summary>
    /// This class determines what identifiers are live-in to a
    /// procedure.
    /// </summary>
    /// <remarks>
    /// The idea is to follow the def-use chains from the def statements in
    /// the procedure entry block to the places where the statements are used.
    /// We record the "width" actually used by the function. This allows us
    /// to handle cases where processor registers are 32-bit, but the code 
    /// only uses the bottom 8 bits.
    /// </remarks>
    public class UsedRegisterFinder :
        InstructionVisitor<BitRange>,
        ExpressionVisitor<BitRange>
    {
        private readonly IReadOnlyProgram program;
        private readonly ProgramDataFlow flow;
        private readonly HashSet<Procedure> scc;
        private readonly Dictionary<PhiAssignment, BitRange> visited;
        private readonly IEventListener eventListener;
        private Identifier? idCur;
        private ProcedureFlow? procFlow;
        private SsaState? ssa;
        private bool useLiveness;

        /// <summary>
        /// Constructs an instance of <see cref="UsedRegisterFinder"/>.
        /// </summary>
        /// <param name="program">The program in which the analysis takes place.</param>
        /// <param name="flow">The data flow of all procedures in the program.</param>
        /// <param name="scc">A stongly connected component in the call graph.</param>
        /// <param name="eventListener"><see cref="IEventListener"/> instance
        /// for reporting diagnostics.
        /// </param>
        public UsedRegisterFinder(
            IReadOnlyProgram program,
            ProgramDataFlow flow,
            IEnumerable<Procedure> scc,
            IEventListener eventListener)
        {
            this.program = program;
            this.flow = flow;
            this.scc = scc.ToHashSet();
            this.eventListener = eventListener;
            this.visited = new Dictionary<PhiAssignment, BitRange>();
        }

        /// <summary>
        /// Compute the live-in and preliminary data types of the procedure 
        /// whose SSA state is in <paramref name="ssaState"/>.
        /// </summary>
        /// <remarks>
        /// Assmumes that any live-in parameters are located in the
        /// entry block of the procedure.</remarks>
        /// <param name="ssaState"></param>
        /// <param name="ignoreUse">If true, disregards <see cref="UseInstruction"/>s
        /// in its analysis.
        /// </param>
        public ProcedureFlow ComputeLiveIn(SsaState ssaState, bool ignoreUse)
        {
            var proc = ssaState.Procedure;
            this.procFlow = flow[proc];
            this.ssa = ssaState;
            this.useLiveness = ignoreUse;
            var store = new TypeStore();
            var desc = new LocalTypeDescender(program, store, new TypeFactory());
            desc.BuildEquivalenceClasses(ssa);
            foreach (var stm in proc.EntryBlock.Statements)
            {
                if (stm.Instruction is not DefInstruction def)
                    continue;
                var sid = ssa.Identifiers[def.Identifier];
                var stg = sid.Identifier.Storage;
                if (IsProcedureArgumentStorage(stg, proc))
                     //$REVIEW: flag groups could theoretically be live in
                     // although it's uncommon.
                {
                    var n = Classify(ssa, sid, stg, ignoreUse);
                    if (!n.IsEmpty)
                    {
                        procFlow.BitsUsed[stg] = n;
                        procFlow.LiveInDataTypes[stg] = DataTypeOf(sid, desc);
                    }
                }
            }
            return procFlow;
        }


        /// <summary>
        /// Returns true if the provided storage could be an argument.
        /// </summary>
        private static bool IsProcedureArgumentStorage(Storage stg, Procedure proc)
        {
            return stg switch
            {
                RegisterStorage _ => true,
                StackStorage stk => proc.Architecture.IsStackArgumentOffset(
                    stk.StackOffset - (proc.Frame.ReturnAddressSize ?? proc.Signature.ReturnAddressOnStack)),
                SequenceStorage _ => true,
                FpuStackStorage _ => true,
                _ => false
            };
        }

        /// <summary>
        /// Compute the bit range used by the SSA identifier <paramref name="sid"/>
        /// </summary>
        /// <param name="ssa"><see cref="SsaState"/> of the procedure being analyzed.</param>
        /// <param name="sid"><see cref="SsaIdentifier"/> being analyzed.</param>
        /// <param name="storage"><see cref="Storage"/> of the identifier being analyzed.</param>
        /// <param name="ignoreUseInstructions">If true, <see cref="UseInstruction"/>s 
        /// are not considered for liveness; otherwise false.
        /// </param>
        /// <returns>A <see cref="BitRange"/> describing the live bits of the 
        /// SSA identifier <paramref name="sid"/>.</returns>
        public BitRange Classify(
            SsaState ssa, 
            SsaIdentifier sid,
            Storage storage,
            bool ignoreUseInstructions)
        {
            this.procFlow = flow[ssa.Procedure];
            this.ssa = ssa;
            this.useLiveness = ignoreUseInstructions;
            if (storage is RegisterStorage ||
                storage is StackStorage ||
                storage is FpuStackStorage ||
                storage is FlagGroupStorage ||
                storage is SequenceStorage)
            {
                var n = Classify(sid);
                return n;
            }
            else
            {
                return BitRange.Empty;
            }
        }

        /// <summary>
        /// Find all places where the SSA identifer <paramref name="sid"/> is used,
        /// discounting any uses in the exit block; uses in the exit block 
        /// model calling procedures uses of return values.
        /// </summary>
        /// <param name="sid"><see cref="SsaIdentifier"/> to classify.</param>
        /// <returns>The bit range used by <paramref name="sid"/>.</returns>
        public BitRange Classify(SsaIdentifier sid)
        {
            var idPrev = idCur;
            idCur = sid.Identifier;
            var result = sid.Uses
                .Aggregate(BitRange.Empty, (w, stm) => w | stm.Instruction.Accept(this));
            idCur = idPrev;
            return result;
        }

        private DataType DataTypeOf(
            SsaIdentifier sidParam,
            LocalTypeDescender typeDescender)
        {
            SsaIdentifier SidOf(PhiArgument a)
            {
                return this.ssa!.Identifiers[(Identifier) a.Value];
            }
            var visited = new HashSet<SsaIdentifier>();
            var wl = new WorkList<SsaIdentifier>();
            wl.Add(sidParam);
            while (wl.TryGetWorkItem(out var sid))
            {
                if (visited.Contains(sid))
                    continue;
                visited.Add(sid);
                foreach (var use in sid.Uses)
                {
                    switch (use.Instruction)
                    {
                    case Assignment ass:
                        typeDescender.Visit(ass.Src);
                        break;
                    case Store store:
                        typeDescender.Visit(store.Src);
                        typeDescender.Visit(store.Dst);
                        break;
                    case SideEffect side:
                        typeDescender.Visit(side.Expression);
                        break;
                    case PhiAssignment phi:
                        wl.AddRange(phi.Src.Arguments.Select(SidOf));
                        break;
                    case Branch branch:
                        typeDescender.Visit(branch.Condition);
                        break;
                    case GotoInstruction g:
                        typeDescender.Visit(g.Target);
                        break;
                    case CallInstruction call:
                        typeDescender.Visit(call.Callee);
                        foreach (var u in call.Uses)
                        {
                            typeDescender.Visit(u.Expression);
                        }
                        break;
                    case SwitchInstruction sw:
                        typeDescender.Visit(sw.Expression);
                        break;
                    case ReturnInstruction ret:
                        if (ret.Expression is not null)
                            typeDescender.Visit(ret.Expression);
                        break;
                    }
                }
            }
            typeDescender.MergeDataTypes();
            return typeDescender.GetType(sidParam.Identifier);
        }

        /// <inheritdoc/>
        public BitRange VisitAssignment(Assignment ass)
        {
            var ssa = this.ssa!;
            switch (ass.Src)
            {
            case Identifier id when id == idCur:
                {
                    // A simple assignment a = b is a copy, and so we must chase
                    // the uses of a.
                    var n = Classify(ssa.Identifiers[ass.Dst]);
                    return n;
                }
            case Slice slice:
                {
                    // a = SLICE(a', b) is also a copy, so we must chase the uses of a'.
                    var n = Classify(ssa.Identifiers[ass.Dst]);
                    n <<= slice.Offset;
                    return n;
                }
            case BinaryExpression bin:
                var idSliced = ConditionCodeEliminator.FindSlicedFlagRegister(bin);
                if (idSliced is not null)
                {
                    var idOld = idCur;
                    var n = Classify(ssa.Identifiers[ass.Dst]);
                    idCur = idOld;
                    return n;
                }
                break;
            case MkSequence seq:
                {
                    // First verify that we are indeed using the sequence.
                    var n = Classify(ssa.Identifiers[ass.Dst]);
                    if (n.IsEmpty)
                        return n;
                    // Now check the elements of the sequence.
                    int offset = (int)seq.DataType.BitSize;
                    var total = new BitRange();
                    foreach (var elem in seq.Expressions)
                    {
                        var bitsElem = (int)elem.DataType.BitSize;
                        offset -= bitsElem;
                        var rangeElem = new BitRange(offset, offset+bitsElem);
                        var intersect = n.Intersect(rangeElem);
                        if (!intersect.IsEmpty)
                        {
                            var r = elem.Accept(this);
                            total |= (r & intersect.Offset(-offset));
                        }
                    }
                    return total;
                }
            }
            return ass.Src.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitBranch(Branch branch)
        {
            return branch.Condition.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitCallInstruction(CallInstruction ci)
        {
            if (ci.Callee is ProcedureConstant pc &&
                pc.Procedure is Procedure procCallee &&
                scc.Contains(procCallee))
            {
                // calls to self will force "loop" of live
                // variables.
                return BitRange.Empty;
            }
            var brFn = ci.Callee.Accept(this);
            var brArgs = ci.Uses.Aggregate(
                    BitRange.Empty,
                    (br, cb) => br | cb.Expression.Accept(this));
            return brFn | brArgs;
        }

        /// <inheritdoc/>
        public BitRange VisitDefInstruction(DefInstruction def)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitGotoInstruction(GotoInstruction gotoInstruction)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitPhiAssignment(PhiAssignment phi)
        {
            // One of the phi arguments was used, but that's a trivial copy. 
            // Classify the dst of the phi statement, but avoid cycles
            // by memoizing the value we obtained.
            if (!visited.TryGetValue(phi, out BitRange value))
            {
                visited[phi] = BitRange.Empty;
                value = Classify(ssa!.Identifiers[phi.Dst]);
                visited[phi] = value;
            }
            return value;
        }

        /// <inheritdoc/>
        public BitRange VisitReturnInstruction(ReturnInstruction ret)
        {
            if (ret.Expression is null)
                return BitRange.Empty;
            return ret.Expression.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitSideEffect(SideEffect side)
        {
            return side.Expression.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitStore(Store store)
        {
            return store.Dst.Accept(this) | store.Src.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitSwitchInstruction(SwitchInstruction si)
        {
            return si.Expression.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitUseInstruction(UseInstruction use)
        {
            if (useLiveness)
            {
                var stg = ((Identifier)use.Expression).Storage;
                var bitrange = procFlow!.BitsLiveOut.Aggregate(
                    BitRange.Empty,
                    (br, entry) =>
                    {
                        if (entry.Key.OverlapsWith(stg))
                            return br | entry.Value.Range;
                        else
                            return br;
                    });
                return bitrange & stg.GetBitRange();
            }
            else
            {
                var br = use.Expression.Accept(this);
                return br;
            }
        }

        /// <inheritdoc/>
        public BitRange VisitAddress(Address addr)
        {
            return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitApplication(Application appl)
        {
            var brFn = appl.Procedure.Accept(this);
            var brArgs = appl.Arguments
                .Aggregate(
                    BitRange.Empty,
                    (br, e) => br | e.Accept(this));
            return brFn | brArgs;
        }

        /// <inheritdoc/>
        public BitRange VisitArrayAccess(ArrayAccess acc)
        {
            var arr = acc.Array.Accept(this);
            var idx = acc.Index.Accept(this);
            return arr | idx;
        }

        /// <inheritdoc/>
        public BitRange VisitBinaryExpression(BinaryExpression binExp)
        {
            return binExp.Left.Accept(this) | binExp.Right.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitCast(Cast cast)
        {
            var n = cast.Expression.Accept(this);
            return new BitRange(n.Lsb, (int)Math.Min(n.Msb, cast.DataType.BitSize));
        }

        /// <inheritdoc/>
        public BitRange VisitComment(CodeComment comment)
        {
            return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitConditionalExpression(ConditionalExpression c)
        {
            return c.Condition.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitConditionOf(ConditionOf cof)
        {
            return cof.Expression.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitConstant(Constant c)
        {
            return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitConversion(Conversion conversion)
        {
            return conversion.Expression.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitDereference(Dereference deref)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitFieldAccess(FieldAccess acc)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitIdentifier(Identifier id)
        {
            if (id == idCur)
                return new BitRange(0, (int)id.DataType.BitSize);
            else
                return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitMemberPointerSelector(MemberPointerSelector mps)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitMemoryAccess(MemoryAccess access)
        {
            return access.EffectiveAddress.Accept(this);
        }

        /// <inheritdoc/>
        public BitRange VisitMkSequence(MkSequence seq)
        {
            return seq.Expressions.Aggregate(
                BitRange.Empty, (range, e) => range | e.Accept(this));
        }

        /// <inheritdoc/>
        public BitRange VisitOutArgument(OutArgument outArgument)
        {
            if (outArgument.Expression is Identifier)
            {
                return BitRange.Empty;
            }
            else
            {
                return outArgument.Expression.Accept(this);
            }
        }

        /// <inheritdoc/>
        public BitRange VisitPhiFunction(PhiFunction phi)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitPointerAddition(PointerAddition pa)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitProcedureConstant(ProcedureConstant pc)
        {
            return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitScopeResolution(ScopeResolution scopeResolution)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public BitRange VisitSegmentedAddress(SegmentedPointer access)
        {
            var useBase = access.BasePointer.Accept(this);
            var useEa = access.Offset.Accept(this);
            return useBase | useEa;
        }

        /// <inheritdoc/>
        public BitRange VisitSlice(Slice slice)
        {
            var use = slice.Expression.Accept(this);
            var useSlice = new BitRange(
                Math.Max(use.Lsb, slice.Offset),
                Math.Min(use.Msb, slice.Offset + (int)slice.DataType.BitSize));
            return useSlice;
        }

        /// <inheritdoc/>
        public BitRange VisitStringConstant(StringConstant str)
        {
            return BitRange.Empty;
        }

        /// <inheritdoc/>
        public BitRange VisitTestCondition(TestCondition tc)
        {
            var use = tc.Expression.Accept(this);
            return use;
        }

        /// <inheritdoc/>
        public BitRange VisitUnaryExpression(UnaryExpression unary)
        {
            return unary.Expression.Accept(this);
        }
    }
}
