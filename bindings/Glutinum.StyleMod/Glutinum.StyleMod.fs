namespace rec Glutinum

open Fable.Core
open Fable.Core.JsInterop
open System

// You need to add Glutinum.Web NuGet package to your project

module StyleMod =

    [<AbstractClass>]
    [<Erase>]
    type Exports =
        [<Import("StyleModule", "style-mod"); EmitConstructor>]
        static member StyleModule (spec: Exports.StyleModule.Spec, ?options: Exports.StyleModule.Options) : StyleModule = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    [<Import("StyleModule", "style-mod")>]
    type StyleModule =
        abstract member getRules: unit -> string
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.Document, ``module``: StyleMod.StyleModule, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.Document, ``module``: ResizeArray<StyleMod.StyleModule>, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.ShadowRoot, ``module``: StyleMod.StyleModule, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.ShadowRoot, ``module``: ResizeArray<StyleMod.StyleModule>, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.DocumentOrShadowRoot, ``module``: StyleMod.StyleModule, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.mount($0, $1, $2)")>]
        static member inline mount (root: Glutinum.Web.DocumentOrShadowRoot, ``module``: ResizeArray<StyleMod.StyleModule>, ?options: StyleModule.Mount.Options): unit = nativeOnly
        [<Emit("import { StyleModule } from \"style-mod\";\nStyleModule.newName()")>]
        static member inline newName () : string = nativeOnly

    [<AllowNullLiteral>]
    [<Interface>]
    type StyleSpec =
        [<EmitIndexer>]
        abstract member Item: propOrSelector: string -> U3<string, float, StyleMod.StyleSpec> option with get, set
        [<Emit("Object.fromEntries($0)")>]
        static member Create (entries: seq<string * U3<string, float, StyleMod.StyleSpec> option>) : StyleSpec = nativeOnly

    module StyleModule =

        module Mount =

            [<AllowNullLiteral>]
            [<Interface>]
            type Options =
                abstract member nonce: string option with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (?nonce: string) : Options = nativeOnly

    module Exports =

        module StyleModule =

            [<AllowNullLiteral>]
            [<Interface>]
            type Spec =
                [<EmitIndexer>]
                abstract member Item: selector: string -> StyleMod.StyleSpec with get, set
                [<Emit("Object.fromEntries($0)")>]
                static member Create (entries: seq<string * StyleMod.StyleSpec>) : Spec = nativeOnly

            [<AllowNullLiteral>]
            [<Interface>]
            type Options =
                abstract member finish: (string -> string) option with get, set
                [<ParamObject; Emit("$0")>]
                static member Create (?finish: (string -> string)) : Options = nativeOnly
