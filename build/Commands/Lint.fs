module Hub.Commands.Lint

open System.IO
open BlackFox.CommandLine
open SimpleExec
open Spectre.Console.Cli
open Hub
open Hub.Utils

type LintSettings() =
    inherit CommandSettings()

let private lockedProjects () =
    Directory.GetFiles(Workspace.bindingsDir, "packages.lock.json", SearchOption.AllDirectories)
    |> Array.filter (fun lockFile -> not (lockFile.Contains "node_modules"))
    |> Array.choose (fun lockFile ->
        Directory.GetFiles(Path.GetDirectoryName lockFile, "*.fsproj") |> Array.tryHead
    )
    |> Array.sort

// Fable restores without enforcing the lock file, only `dotnet restore` fails on a stale one (NU1004)
let private restore () =
    for project in lockedProjects () do
        let relative = Workspace.relative project
        printfn $"Restoring {relative}"

        try
            Shell.run
                "dotnet"
                (CmdLine.empty
                 |> CmdLine.appendRaw "restore"
                 |> CmdLine.appendRaw project
                 |> CmdLine.appendRaw "--force")
                Workspace.root
        with :? ExitCodeException ->
            failwith
                $"The lock file of {relative} is out of date, run `dotnet restore --force-evaluate {relative}` and commit it"

type LintCommand() =
    inherit Command<LintSettings>()

    override _.Execute(_, _) =
        Command.Run("dotnet", "fantomas --check build bindings")
        restore ()
        0
