# Courier

**Courier** is a lightweight, cross-platform REST API client.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Clone & Run

```bash
git clone https://github.com/fuseraft/courier.git
cd courier

# Restore packages
dotnet restore

# Build & run (debug mode)
dotnet run --project courier

# Or publish a self-contained executable
dotnet publish -c Release -r win-x64 --self-contained true
# (change -r to: osx-x64, linux-x64, etc.)
```

## How to Use

1. Enter the target URL
2. Choose HTTP method (GET/POST/etc.)
3. (Optional) Add headers using the **Add Header** button
4. (Optional) Enter request body for POST/PUT/PATCH
5. Click **Send Request**
6. See status, headers and body in the **Response** tab

## Screenshots

### Main Interface
![Main window](examples/request.png)

### Response View
![Response view](examples/response.png)

## Planned / Possible Future Features

- Save / load requests (collections)
- Environment variables / variables substitution
- Response time & size info
- Authentication presets (Basic, Bearer, OAuth2)
- Export to cURL / HTTP file

Contributions welcome!

## License

MIT License
