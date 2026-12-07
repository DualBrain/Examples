# Network Demo

A small chat over the Network extension: a server and clients that pass messages over TCP.

**Level:** 301

It is a console program, because the extension does not need the engine. The handshake only checks that the other end speaks the protocol and nothing is encrypted or password protected, so use it on a trusted network. It needs network access (the default run uses the local machine only).

## Run it

```
dotnet run
```

With no arguments it runs a server and two clients (Ada and Grace) inside the one program for about a second and a half and prints what happens: the welcome, a join notice, two chat lines and a ping round trip time.

To chat for real, run a server with `dotnet run -- server [port] [all]` (the default port is 60000; type a line to send it to every client, an empty line stops it; it only accepts clients on this machine unless you add `all`) and join it from another terminal with `dotnet run -- client host port name`. In a client, type a line and press Enter to chat, or an empty line to leave.

## What it shows

- A `ServerInterface(Of T)` subclass that handles `OnClientConnect`, `OnClientValidated`, `OnClientDisconnect` and `OnMessage`
- A `ClientInterface(Of T)` with `Connect`, `Send` and an `Incoming` queue
- Building `Message(Of T)` values with `Push`, `PushString`, `Pop` and `PopString`, using an enum for the message ids
- Sending to one client or to every client (`MessageClient`, `MessageAllClients`), and an echoed ping for timing
- Driving the server with `Update` from a loop, and `NetworkLog.Handler` to see what the network code does
