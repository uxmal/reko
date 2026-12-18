#region License
/*
 * Copyright (C) 1999-2026 Pavel Tomin.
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
using Reko.Core.Collections;
using Reko.Core.Memory;
using Reko.Core.Types;
using System;

namespace Reko.Scanning
{
    /// <summary>
    /// The purpose of this class is to discover interesting global variables.
    /// In particular, we want to discover pointers to procedures in global
    /// data.
    /// </summary>
    public class GlobalDataWorkItem : WorkItem, IDataTypeVisitor
    {
        private readonly IScannerServices scanner;
        private readonly Program program;
        private readonly DataType dt;
        private readonly EndianImageReader rdr;

        /// <summary>
        /// Constructs a new instance of the <see cref="GlobalDataWorkItem"/> class.
        /// </summary>
        /// <param name="scanner">Scanner instance that created this work item.</param>
        /// <param name="program">Program being analyzed.</param>
        /// <param name="addr">The address at which this global data object is located.</param>
        /// <param name="rdr"><see cref="EndianImageReader"/> positioned at the global data object.</param>
        /// <param name="dt"><see cref="DataType"/> of the data object.</param>
        /// <param name="name">Optional name of the data object.</param>
        public GlobalDataWorkItem(
            IScannerServices scanner,
            Program program,
            Address addr,
            EndianImageReader rdr,
            DataType dt,
            string? name) : base(addr)
        {
            this.scanner = scanner;
            this.program = program;
            this.dt = dt;
            this.rdr = rdr;
        }

        /// <inheritdoc/>
        public override void Process()
        {
            dt.Accept(this);
        }

        /// <inheritdoc/>
        public void VisitArray(ArrayType at)
        {
            if (at.Length <= 0)
            {
                scanner.Warn(Address, "User-specified arrays must have a positive size.");
                return;
            }
            for (int i = 0; i < at.Length; ++i)
            {
                at.ElementType.Accept(this);
            }
        }

        /// <inheritdoc/>
        public void VisitClass(ClassType ct)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public void VisitCode(CodeType c)
        {
            program.ImageMap.TerminateItem(rdr.Address);
        }

        /// <inheritdoc/>
        public void VisitEnum(EnumType e)
        {
            rdr.Offset += e.MeasureSize();
        }

        /// <inheritdoc/>
        public void VisitEquivalenceClass(EquivalenceClass eq)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public void VisitFunctionType(FunctionType ft)
        {
            var addr = rdr.Address;
            //$TODO: if address is odd and we're dealing with an ARM binary,
            // the arch should be arm-thumb.
            scanner.EnqueueUserProcedure(program.Architecture, addr, ft, null);
        }

        /// <inheritdoc/>
        public void VisitPrimitive(PrimitiveType pt)
        {
            rdr.Offset += pt.Size;
        }

        /// <inheritdoc/>
        public void VisitMemberPointer(MemberPointer memptr)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public void VisitPointer(PointerType ptr)
        {
            if (!rdr.TryRead(PrimitiveType.Create(Domain.Pointer, ptr.BitSize), out var c))
                return;
            if (c.IsZero)
                return;
            var addr = Address.FromConstant(c);
            if (!program.Memory.IsValidAddress(addr))
                return;

            scanner.EnqueueUserGlobalData(addr, ptr.Pointee, null);
        }

        /// <inheritdoc/>
        public void VisitReference(ReferenceTo refTo)
        {
            throw new NotSupportedException("Global variables cannot be references.");
        }

        /// <inheritdoc/>
        public void VisitString(StringType str)
        {
            var offsetStart = rdr.Offset;
            var addr = rdr.Address;
            if (str.LengthPrefixType is null)
            {
                // Null terminated string
                if (str.ElementType.Size == 1)
                {
                    // Byte-sized characters
                    while (rdr.TryReadByte(out byte b))
                    {
                        if (b == 0)
                            break;
                    }

                    var len = rdr.Offset - offsetStart;
                    program.ImageMap.AddItemWithSize(
                        addr, new ImageMapItem(addr, (uint) len)
                        {
                            DataType = str
                        });
                    return;
                }
            }
            else if (str.ElementType.Size == 1 && 
                rdr.TryRead(str.LengthPrefixType, out var cLength))
            {
                // Length-prefixed string (e.g. a Pascal string).
                var length = cLength.ToInt64();
                var size = str.LengthPrefixType.Size + Math.Max(0, length);
                program.ImageMap.AddItemWithSize(
                    addr, new ImageMapItem(addr, (uint) size)
                    {
                        DataType = str
                    });
                rdr.Offset = offsetStart + size;
                return;
            }
            // Other kinds of strings aren't supported yet; leave them alone.
            scanner.Warn(addr, "Unsupported string type {0}.", str);
        }

        /// <inheritdoc/>
        public void VisitStructure(StructureType str)
        {
            var structOffset = rdr.Offset;
            for (int i = 0; i < str.Fields.Count; ++i)
            {
                rdr.Offset = structOffset + str.Fields[i].Offset;
                str.Fields[i].DataType.Accept(this);
            }
            rdr.Offset = structOffset + str.GetInferredSize();
        }

        /// <inheritdoc/>
        public void VisitTypeReference(TypeReference typeref)
        {
            typeref.Referent.Accept(this);
        }

        /// <inheritdoc/>
        public void VisitTypeVariable(TypeVariable tv)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public void VisitUnion(UnionType ut)
        {
            // It isn't known which alternative of the union is stored here, 
            // so its contents can't be traced. Skip over it.
            rdr.Offset += ut.MeasureSize();
        }

        /// <inheritdoc/>
        public void VisitUnknownType(UnknownType ut)
        {
        }

        /// <inheritdoc/>
        public void VisitVoidType(VoidType voidType)
        {
        }
    }
}
