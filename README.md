# MCP Dev Notes

Notes backend built with .NET 10, an MVC notes viewer, a REST API, Swagger UI, and an HTTP MCP server.

## Run

```powershell
dotnet restore
dotnet run --project .\NotesBackend\NotesBackend.csproj
```

By default, the HTTP profile uses:

- MVC notes viewer: `http://localhost:5233/notes`
- REST API: `http://localhost:5233/api/notes`
- Swagger UI: `http://localhost:5233/swagger`
- OpenAPI JSON: `http://localhost:5233/openapi/v1.json`
- MCP HTTP: `http://localhost:5233/mcp`

The launch profiles are configured to open the browser at `/notes` when the project starts.

Notes are stored in `NotesBackend/Data/notes.json`.

## Web Notes Viewer

Open the MVC page at:

```text
http://localhost:5233/notes
```

The page shows notes in a two-panel layout:

- The left sidebar lists all notes ordered by last update date.
- The main panel displays the selected note content.
- The `Refrescar` button reloads the page so notes created through REST or MCP become visible.

## REST API

Create a note:

```http
POST http://localhost:5233/api/notes
Content-Type: application/json

{
  "title": "Product idea",
  "content": "Validate a notes backend exposed through REST and MCP."
}
```

List notes:

```http
GET http://localhost:5233/api/notes
```

Search notes:

```http
GET http://localhost:5233/api/notes/search?query=backend
```

Read a note:

```http
GET http://localhost:5233/api/notes/{id}
```

Delete a note:

```http
DELETE http://localhost:5233/api/notes/{id}
```

## MCP Server Usage

The MCP server uses Streamable HTTP at `http://localhost:5233/mcp` and the official `ModelContextProtocol.AspNetCore` SDK.

Available tools:

- `create_note`: creates a note with `title` and `content`.
- `list_notes`: lists notes ordered by update date.
- `search_notes`: searches by title or content using `query`.
- `delete_note`: deletes a note using `id`.

Available resource:

- `notes://{id}`: reads a note as a `text/markdown` resource.

### HTTP MCP Client Configuration

Use this server URL:

```text
http://localhost:5233/mcp
```

If your client asks for headers, use:

```text
Accept: application/json, text/event-stream
MCP-Protocol-Version: 2025-06-18
```

### JSON-RPC Examples

Initialize:

```powershell
Invoke-RestMethod `
  -Uri http://localhost:5233/mcp `
  -Method Post `
  -Headers @{ Accept = "application/json, text/event-stream" } `
  -ContentType "application/json" `
  -Body '{
    "jsonrpc": "2.0",
    "id": 1,
    "method": "initialize",
    "params": {
      "protocolVersion": "2025-06-18",
      "capabilities": {},
      "clientInfo": { "name": "manual-test", "version": "1.0.0" }
    }
  }'
```

List tools:

```powershell
Invoke-RestMethod `
  -Uri http://localhost:5233/mcp `
  -Method Post `
  -Headers @{
    Accept = "application/json, text/event-stream"
    "MCP-Protocol-Version" = "2025-06-18"
  } `
  -ContentType "application/json" `
  -Body '{ "jsonrpc": "2.0", "id": 2, "method": "tools/list", "params": {} }'
```

Create a note through MCP:

```powershell
Invoke-RestMethod `
  -Uri http://localhost:5233/mcp `
  -Method Post `
  -Headers @{
    Accept = "application/json, text/event-stream"
    "MCP-Protocol-Version" = "2025-06-18"
  } `
  -ContentType "application/json" `
  -Body '{
    "jsonrpc": "2.0",
    "id": 3,
    "method": "tools/call",
    "params": {
      "name": "create_note",
      "arguments": {
        "title": "MCP note",
        "content": "Created from a tools/call request."
      }
    }
  }'
```

Read a note as a resource:

```powershell
Invoke-RestMethod `
  -Uri http://localhost:5233/mcp `
  -Method Post `
  -Headers @{
    Accept = "application/json, text/event-stream"
    "MCP-Protocol-Version" = "2025-06-18"
  } `
  -ContentType "application/json" `
  -Body '{
    "jsonrpc": "2.0",
    "id": 4,
    "method": "resources/read",
    "params": { "uri": "notes://REPLACE_WITH_ID" }
  }'
```
