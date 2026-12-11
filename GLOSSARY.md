# NoComments

A Roslyn analyzer package that treats every comment in C# and Razor source as a violation, so intent has to be expressed in code.

## Language

**Comment**:
A developer's note in C# or Razor source, in one of the comment forms. Directives (`#region`, `#pragma`, `#nullable`), shebang lines, disabled `#if` text and HTML comments (`<!-- -->`) are not comments.
_Avoid_: Remark, annotation

**Razor file**:
A `.razor` or `.cshtml` file. Its C# (in `@code`, `@functions`, `@{ }` and `@( )`) is C# source; its markup is not.

### Comment forms

**Single-line comment**:
A comment starting with `//` that is not a documentation comment.
_Avoid_: Line comment, inline comment

**Multi-line comment**:
A comment delimited by `/*` and `*/` that is not a documentation comment.
_Avoid_: Block comment, delimited comment

**Documentation comment**:
A `///` or `/** */` comment in a project that generates documentation. Where documentation isn't generated, these are single-line and multi-line comments.
_Avoid_: XML comment, doc comment

**Razor comment**:
A comment delimited by `@*` and `*@` in a Razor file.
_Avoid_: Razor block comment, at-star comment

### Comment categories

**Comment audit**:
The work of giving every comment in a codebase a category and a destination, so that the rules can be enabled with no comments left.
_Avoid_: Comment cleanup, comment migration

**Decision comment**:
A comment that records a choice that is hard to reverse, surprising without context and the result of a real trade-off. Its destination is an ADR.
_Avoid_: Rationale comment, design note

**Excuse comment**:
A comment that admits the code is knowingly worse than it should be: a hack, a workaround, temporary code or deferred work. Its destination is an issue.
_Avoid_: TODO, hack comment, tech-debt comment

**Intent comment**:
A comment that says what code does or why, which names, types or tests could say instead. A decision that fails one of the three tests of a decision comment is an intent comment.
_Avoid_: Explanatory comment, clarifying comment

**Tool comment**:
A comment that a tool reads as an instruction, such as a ReSharper suppression or a language-injection marker. Not a directive: directives are not comments.
_Avoid_: Directive, pragma comment

**Legal comment**:
A license or copyright notice.
_Avoid_: License header, copyright header

**Commented-out code**:
Code turned into a comment so that it no longer compiles.
_Avoid_: Dead code

**Noise comment**:
A comment that repeats what the code already says.
_Avoid_: Redundant comment, obvious comment

### Scope

**Generated code**:
Source that Roslyn's generated-code detection classifies as generated. Comments in it are never reported, except comments a person wrote in a Razor file, which Roslyn only sees through the generated code.
_Avoid_: Auto-generated code, designer code

**Suppression**:
A standard .NET mechanism that silences a reported diagnostic without changing the comment, such as `[SuppressMessage]`, `#pragma warning disable` or an `.editorconfig` severity of `none`. Comment-based suppression does not exist here.
_Avoid_: Exemption, ignore, allow-list
