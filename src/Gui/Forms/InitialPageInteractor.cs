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
using Reko.Core.Assemblers;
using Reko.Core.Loading;
using Reko.Core.Services;
using Reko.Gui.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Reko.Gui.Forms
{
    /// <summary>
    /// The Initial state is when no project has been loaded.
    /// </summary>
    public interface InitialPageInteractor : IPhasePageInteractor
    {
        ValueTask<bool> OpenBinary(string file);
        ValueTask<bool> OpenBinaryAs(string file, LoadDetails details);
        ValueTask<bool> Assemble(string file, IAssembler asm, IPlatform platform);
    }

    /// <summary>
    /// Handles interactions on InitialPage.
    /// </summary>
    public class InitialPageInteractorImpl : PhasePageInteractorImpl, InitialPageInteractor
    {
        public InitialPageInteractorImpl(IServiceProvider services) : base(services)
        {
        }

        protected virtual IDecompiler CreateDecompiler(Project project)
        {
            return new Decompiler(project, Services);
        }

        public override bool QueryStatus(CommandID cmdId, CommandStatus status, CommandText text)
        {
            if (cmdId.Guid == CmdSets.GuidReko)
            {
                switch ((CmdIds)cmdId.ID)
                {
                case CmdIds.ViewGoToAddress:
                case CmdIds.ViewShowAllFragments:
                case CmdIds.ViewShowUnscanned:
                case CmdIds.ActionMarkProcedure:
                case CmdIds.ActionRestartDecompilation:
                    status.Status = 0;
                    return true;
                case CmdIds.ActionFinishDecompilation:
                    status.Status = CanAdvance
                        ? MenuStatus.Visible | MenuStatus.Enabled
                        : MenuStatus.Visible; return true;
                case CmdIds.ActionNextPhase:
                    status.Status = CanAdvance 
                        ? MenuStatus.Visible | MenuStatus.Enabled
                        : MenuStatus.Visible;
                    text.Text = NeedsScanning() 
                        ? Resources.ScanBinaries 
                        : Resources.AnalyzeDataflow;
                    return true;
                }
            }
            return base.QueryStatus(cmdId, status, text);
        }

        public void EnableControls()
        {
        }

        public override void PerformWork(IWorkerDialogService workerDlgSvc)
        {
        }

        public override void EnterPage()
        {
            EnableControls();
        }

        public override bool LeavePage()
        {
            return (Decompiler is not null);
        }

        public override IPhasePageInteractor NextPage(DecompilerPhases decompilerPhases)
        {
            //$TODO: go to preScanning if openas... specified "use heuristics"
            return decompilerPhases.Scanning;
        }

        /// <summary>
        /// Open the specified file.
        /// </summary>
        /// <param name="file">The file system path to the file.</param>
        public async ValueTask<bool> OpenBinary(string file)
        {
            var ldr = Services.RequireService<ILoader>();
            var svc = Services.RequireService<IWorkerDialogService>();
            ILoadedImage? loadedImage = null;
            var imageUri = ImageLocation.FromUri(file);
            bool exceptionThrown = !await svc.StartBackgroundWork("Opening file", () =>
            {
                var eventListener = Services.RequireService<IEventListener>();
                eventListener.Progress.ShowStatus("Loading file.");
                loadedImage = ldr.Load(imageUri);
                eventListener.Progress.ShowStatus("Loaded file.");
            });
            if (exceptionThrown)
            {
                // We've already reported the exception, so we should stop in our tracks.
                return false;
            }
            switch (loadedImage)
            {
            case Program program:
                loadedImage = Project.FromSingleProgram(program);
                break;
            case IArchive archive:
                loadedImage = await LoadFromArchive(archive, ldr);
                break;
            case Blob blob:
                var details = await ShowOpenBinaryAsDialog(file);
                if (details is null)
                    return false;
                details.Location = blob.Location;
                var rawProgram = ldr.ParseRawImage(blob.Image, null, details);
                loadedImage = Project.FromSingleProgram(rawProgram);
                break;
            }
            if (loadedImage is not Project project)
            {
                return false;
            }

            await EnsureOutputDirectories(project);
            this.Decompiler = CreateDecompiler(project);
            Decompiler.ExtractResources();
            var browserSvc = Services.RequireService<IProjectBrowserService>();
            var procListSvc = Services.RequireService<IProcedureListService>();
            browserSvc.Load(project);
            browserSvc.Show();
            procListSvc.Clear();
            ShowLowLevelWindow();
            return true;
        }

        private async ValueTask<LoadDetails?> ShowOpenBinaryAsDialog(string file)
        {
            var uiSvc = Services.RequireService<IDecompilerShellUiService>();
            var dlgFactory = Services.RequireService<IDialogFactory>();
            using var dlg = dlgFactory.CreateOpenAsDialog(file);
            return await uiSvc.ShowModalDialog(dlg);
        }

        public async ValueTask<bool> OpenBinaryAs(string file, LoadDetails details)
        {
            var ldr = Services.RequireService<ILoader>();
            IWorkerDialogService svc = Services.RequireService<IWorkerDialogService>();
            if (!await svc.StartBackgroundWork("Loading program", delegate ()
            {
                var eventListener = Services.RequireService<IEventListener>();
                eventListener.Progress.ShowStatus("Loading source program.");
                var imageUri = ImageLocation.FromUri(file);
                details.Location = imageUri;
                Program program;
                try
                {
                    program = ldr.LoadRawImage(details);
                }
                catch (Exception ex)
                {
                    Services.RequireService<IDecompilerShellUiService>()
                        .ShowError(ex, "An error occurred when opening {0}.", file);
                    return;
                }
                var project = Project.FromSingleProgram(program);
                this.Decompiler = CreateDecompiler(project);
                eventListener.Progress.ShowStatus("Source program loaded.");
            }))
                return false;
            var browserSvc = Services.RequireService<IProjectBrowserService>();
            var procListSvc = Services.RequireService<IProcedureListService>();
            var project = Decompiler?.Project;
            if (project is not null)
            {
                await EnsureOutputDirectories(project);
                Decompiler!.ExtractResources();
                browserSvc.Load(project);
                browserSvc.Show();
                procListSvc.Clear();
                ShowLowLevelWindow();
                if (string.IsNullOrEmpty(details.LoadAddress) && project.Programs.Count == 1)
                {
                    var bafListSvc = Services.RequireService<IBaseAddressFinderService>();
                    bafListSvc.Show(project.Programs[0]);
                }
                return true;
            }
            else
            {
                browserSvc.Clear();
                procListSvc.Clear();
                return false;
            }
        }

        private async ValueTask<Project?> LoadFromArchive(IArchive archive, ILoader loader)
        {
            var abSvc = Services.RequireService<IArchiveBrowserService>();
            while (await abSvc.SelectFileFromArchive(archive) is ArchivedFile archiveFile)
            {
                var image = archiveFile.LoadImage(Services, null);
                if (image is Blob blob)
                {
                    // The archive itself doesn't know the format of the blob,
                    // perhaps Reko does.
                    image = loader.ParseBinaryImage(blob.Location, blob.Image, null, null, null, null);
                }
                switch (image)
                {
                case Program program:
                    Debug.Assert(program.Location is not null);
                    return Project.FromSingleProgram(program);
                case Blob blob2:
                    //$TODO: make 'filename' textbox readonly when there are fragments in path.
                    var loadDetails = await ShowOpenBinaryAsDialog(blob2.Location.FilesystemPath);
                    if (loadDetails is null)
                        return null;
                    loadDetails.Location = blob2.Location;
                    var rawProgram = loader.ParseRawImage(blob2.Image, null, loadDetails);
                    return Project.FromSingleProgram(rawProgram);
                case IArchive nestedArchive:
                    archive = nestedArchive;
                    break;
                default:
                    throw new NotImplementedException();
                }
            }
            return null;
        }

        private void ShowLowLevelWindow()
        {
            if (Decompiler?.Project is null)
                return;
            if (Decompiler.Project.Programs.Any(p => p.NeedsScanning))
            {
                var memSvc = Services.RequireService<ILowLevelViewService>();
                memSvc.ViewImage(Decompiler.Project.Programs.First(p => p.NeedsScanning));
            }
        }

        public async ValueTask<bool> Assemble(string file, IAssembler asm, IPlatform platform)
        {
            var ldr = Services.RequireService<ILoader>();
            var svc = Services.RequireService<IWorkerDialogService>();
            await svc.StartBackgroundWork("Loading program", delegate()
            {
                var eventListener = Services.RequireService<IEventListener>();
                eventListener.Progress.ShowStatus("Assembling program.");
                var asmFileLocation = ImageLocation.FromUri(file);
                var program = ldr.AssembleExecutable(asmFileLocation, asm, platform, default);
                var project = Project.FromSingleProgram(program);
                this.Decompiler = CreateDecompiler(project);
                eventListener.Progress.ShowStatus("Assembled program.");
            });
            if (Decompiler?.Project is null)
                return false;
            await EnsureOutputDirectories(Decompiler.Project);
            Decompiler.ExtractResources();
            var browserSvc = Services.RequireService<IProjectBrowserService>();
            browserSvc.Load(Decompiler.Project);
            browserSvc.Show();
            ShowLowLevelWindow();
            return true;
        }

        /// <summary>
        /// Make sure that the output directories of each program in the
        /// <paramref name="project"/> can be created. If a directory can't
        /// be created (e.g. because the binary is located in a write-protected
        /// directory like /bin), the user is asked to select a different 
        /// folder in which to write the output files.
        /// </summary>
        /// <param name="project">Project whose programs' output directories
        /// are to be checked.</param>
        protected async ValueTask EnsureOutputDirectories(Project project)
        {
            var fsSvc = Services.GetService<IFileSystemService>();
            var uiSvc = Services.GetService<IDecompilerUIService>();
            if (fsSvc is null || uiSvc is null)
                return;
            foreach (var program in project.Programs)
            {
                await EnsureOutputDirectories(program, fsSvc, uiSvc);
            }
        }

        private async ValueTask EnsureOutputDirectories(
            Program program,
            IFileSystemService fsSvc, 
            IDecompilerUIService uiSvc)
        {
            var (failedDir, exception) = TryCreateOutputDirectories(program, fsSvc);
            if (failedDir is null)
                return;
            var suggestedDir = SuggestOutputDirectory(program);
            for (;;)
            {
                var nl = Environment.NewLine;
                var useSuggested = await uiSvc.Prompt(
                    $"Unable to create the output directory '{failedDir}'.{nl}{exception?.Message}{nl}{nl}" +
                    $"Do you want to write the output files to '{suggestedDir}' instead?{nl}" +
                    "Choose 'No' to select a different folder.");
                string? newDir = useSuggested
                    ? suggestedDir
                    : await uiSvc.ShowSelectFolderDialog(
                        "Select a folder in which Reko will write its output files",
                        suggestedDir);
                if (string.IsNullOrEmpty(newDir))
                {
                    // User cancelled; leave the directories as they are. Any 
                    // subsequent attempts to write output will report errors.
                    var listener = Services.GetService<IEventListener>();
                    listener?.Warn(
                        "No output directory selected; Reko will be unable to write output files to '{0}'.",
                        failedDir);
                    return;
                }
                program.SetOutputDirectory(Path.GetFullPath(newDir));
                (failedDir, exception) = TryCreateOutputDirectories(program, fsSvc);
                if (failedDir is null)
                    return;
            }
        }

        /// <summary>
        /// Attempts to create the output directories of the <paramref name="program"/>.
        /// </summary>
        /// <returns>A tuple of the directory that couldn't be created and the 
        /// exception that was thrown, or (null, null) if all directories could 
        /// be created.
        /// </returns>
        private static (string?, Exception?) TryCreateOutputDirectories(Program program, IFileSystemService fsSvc)
        {
            var dirs = new List<string?>
            {
                program.DisassemblyDirectory,
                program.SourceDirectory,
                program.IncludeDirectory,
            }.Distinct();
            foreach (var dir in dirs)
            {
                if (string.IsNullOrEmpty(dir))
                    continue;
                try
                {
                    fsSvc.CreateDirectory(dir);
                }
                catch (Exception ex)
                {
                    return (dir, ex);
                }
            }
            return (null, null);
        }

        /// <summary>
        /// Suggests an output directory in the user's home directory, named
        /// after the file being opened, with its extension replaced by ".reko".
        /// </summary>
        private static string SuggestOutputDirectory(Program program)
        {
            var homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var fileName = program.Location is not null
                ? Path.GetFileName(program.Location.FilesystemPath)
                : program.Name;
            if (string.IsNullOrEmpty(fileName))
                fileName = "program";
            return Path.Combine(homeDir, Path.ChangeExtension(fileName, ".reko"));
        }

        private bool NeedsScanning()
        {
            return
                Decompiler is not null &&
                Decompiler.Project is not null &&
                Decompiler.Project.Programs.Any(p => p.NeedsScanning);
        }
    }
}