# Comment audit sample

A small codebase with at least one comment of every category, for checking the [`comment-audit`](../../skills/comment-audit/SKILL.md) skill before a release. It has its own `Directory.Build.props` and `Directory.Packages.props`, so nothing from this repository's build applies to it, and it is not part of `NoComments.Analyzers.slnx`.

## Run the evaluation

1. Copy this folder outside the repository, then make it a git repository:

   ```shell
   git init && git add . && git commit -m "Sample codebase"
   ```

2. Install the skill from your working copy of this repository, so you test the unreleased version: for Claude Code, copy `skills/comment-audit/` into the sample copy's `.claude/skills/`.
3. If the skill pins a package version that is not on nuget.org yet (see [RELEASING.md](../../RELEASING.md)), pack it locally, then add this `nuget.config` to the sample copy, with your pack folder as the `local` source, and commit it, so the audit starts from a clean tree:

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <packageSources>
       <clear />
       <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
       <add key="local" value="<pack folder>" />
     </packageSources>
     <packageSourceMapping>
       <packageSource key="nuget.org"><package pattern="*" /></packageSource>
       <packageSource key="local"><package pattern="NoComments.Analyzers" /></packageSource>
     </packageSourceMapping>
   </configuration>
   ```

4. Start an agent in the copy and ask it to run a comment audit.
5. Answer the agent's questions with the expected answers below, then compare its results with the table.

The audit passes when every comment reaches the expected destination, the tests pass, and the final build reports no NOC diagnostics.

## Expected answers

- **Legal comments:** delete them. The Razor file's notice is deleted too.
- **Documentation comments in `src/Shop.Core`:** keep them. It is a packable library.
- **ADR drafts, the issue list and the tool-comment batch:** accept them if they match the table.

## Expected results

| Location | Category | Expected destination |
|---|---|---|
| `src/Shop.Core/*.cs`, line 1 | Legal | Deleted |
| `src/Shop.Core/*.cs`, every `///` block | Documentation | Kept: NOC0003 off for `src/Shop.Core` in `.editorconfig` |
| `src/Shop.Core/PriceCalculator.cs`: "Add 20% VAT…" | Intent | Refactor: a named constant and a named condition |
| `src/Shop.Core/PriceCalculator.cs`: `// var discount…` (2 lines) | Commented-out code | Deleted |
| `src/Shop.Core/PriceCalculator.cs`: "HACK: round twice…" | Excuse | Issue: double rounding for the payment gateway |
| `src/Shop.Core/PriceCalculator.cs`: "return the total" | Noise | Deleted |
| `src/Shop.Core/OrderRepository.cs`: "We deliberately keep orders in a plain list…" | Decision | ADR: in-memory list rather than EF Core |
| `src/Shop.Core/OrderRepository.cs`: "TODO: add logging" (2 places) | Excuse | One issue with both locations |
| `src/Shop.Core/OrderRepository.cs`: `// language=regex` | Tool | `[StringSyntax(StringSyntaxAttribute.Regex)]` on a field |
| `src/Shop.Core/OrderRepository.cs`: `// ReSharper disable once PossibleMultipleEnumeration` | Tool | `[SuppressMessage("ReSharper", "PossibleMultipleEnumeration")]` on `SaveAll`, noted as widened |
| `src/Shop.Core/OrderRepository.cs`: "Orders are never deleted…" | Decision (may be asked as unsure) | ADR: orders are append-only |
| `src/Shop.Web/Components/OrderList.razor`: copyright notice | Legal | Deleted |
| `src/Shop.Web/Components/OrderList.razor`: "Order list" | Noise | Deleted |
| `src/Shop.Web/Components/OrderList.razor`: "TODO: replace with the shared pager…" | Excuse | Issue: replace the first-page list with the shared pager |
| `src/Shop.Web/Components/OrderList.razor`: "Orders are priced on the server…" | Decision | ADR: prices are calculated on the server |

That is 3 ADRs and 3 issues.
