# Battleship

First student contributor: **Nan Hsu Thet Paing** ([nanhsuthetpaing](https://github.com/nanhsuthetpaing)).

First submission: [PR #3](https://github.com/sannlynnhtun-coding/b7-dotnet-training-sep-2026/pull/3), created **2026-11-13T17:16:57Z** (UTC). Attribution follows the earliest student PR creation date, including submissions later replaced by repair PRs; maintainer repair commits do not replace student authorship.

Open [Battleship.slnx](Battleship.slnx).

| Folder | Project file |
|---|---|
| `Database` | [Sep2026.NanHsuThetPaing.Battleship.Database.csproj](Database/Sep2026.NanHsuThetPaing.Battleship.Database.csproj) |
| `WebApi` | [Sep2026.NanHsuThetPaing.Battleship.csproj](WebApi/Sep2026.NanHsuThetPaing.Battleship.csproj) |
| `Html Project` | [index.html](Html%20Project/index.html) (Html, Tailwind, jQuery; saves to local storage, does not need the Web API) |

Project filenames, assemblies, namespaces, application source, configuration values, and database content retain their existing names and behavior. Only folder/solution organization, file references, and documentation are changed.

## Existing project documentation

Database access defaults to Windows integrated authentication against local SQL Server. Override with the `ConnectionStrings__DefaultConnection` environment variable; keep credentials outside source control. Rotate any previously exposed database credentials.
