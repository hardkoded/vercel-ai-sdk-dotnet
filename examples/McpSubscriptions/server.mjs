import { createServer } from 'node:http';

const protocolVersion = '2026-07-28';
const port = Number(process.env.PORT ?? 3003);

const supportedResources = new Set(['file:///status.json', 'file:///notes.md']);

function json(response, status, body) {
  response.writeHead(status, { 'content-type': 'application/json' });
  response.end(JSON.stringify(body));
}

const server = createServer((request, response) => {
  if (request.method !== 'POST' || request.url !== '/mcp') {
    json(response, 404, { error: 'Not found' });
    return;
  }

  let raw = '';
  request.on('data', chunk => (raw += chunk));
  request.on('end', () => {
    const body = JSON.parse(raw);

    if (
      request.headers['mcp-protocol-version'] !== protocolVersion ||
      body.params?._meta?.['io.modelcontextprotocol/protocolVersion'] !==
        protocolVersion
    ) {
      json(response, 400, {
        jsonrpc: '2.0',
        id: body.id,
        error: {
          code: -32022,
          message: 'Unsupported protocol version',
          data: {
            requested: request.headers['mcp-protocol-version'],
            supported: [protocolVersion],
          },
        },
      });
      return;
    }

    switch (body.method) {
      case 'server/discover': {
        json(response, 200, {
          jsonrpc: '2.0',
          id: body.id,
          result: {
            resultType: 'complete',
            supportedVersions: [protocolVersion],
            capabilities: {
              tools: { listChanged: true },
              resources: { subscribe: true, listChanged: true },
              prompts: { listChanged: true },
            },
            _meta: {
              'io.modelcontextprotocol/serverInfo': {
                name: 'ai-sdk-mcp-subscriptions-example',
                version: '1.0.0',
              },
            },
          },
        });
        return;
      }

      case 'subscriptions/listen': {
        const requested = body.params?.notifications ?? {};
        const honored = {
          ...(requested.toolsListChanged ? { toolsListChanged: true } : {}),
          ...(requested.promptsListChanged ? { promptsListChanged: true } : {}),
          ...(requested.resourcesListChanged
            ? { resourcesListChanged: true }
            : {}),
          ...(requested.resourceSubscriptions != null
            ? {
                resourceSubscriptions: requested.resourceSubscriptions.filter(
                  uri => supportedResources.has(uri),
                ),
              }
            : {}),
        };

        const subscriptionId = body.id;
        const meta = { 'io.modelcontextprotocol/subscriptionId': subscriptionId };
        response.writeHead(200, { 'content-type': 'text/event-stream' });
        response.flushHeaders();

        const timers = [];
        const writeMessage = payload => {
          if (!response.writableEnded) {
            response.write(
              `event: message\ndata: ${JSON.stringify(payload)}\n\n`,
            );
          }
        };

        // Emit an SSE keep-alive comment before acknowledging the subscription
        response.write(':\n\n');

        writeMessage({
          jsonrpc: '2.0',
          method: 'notifications/subscriptions/acknowledged',
          params: { notifications: honored, _meta: meta },
        });

        timers.push(
          setTimeout(() => {
            if (!response.writableEnded) {
              response.write(':\n\n');
            }
            if (honored.toolsListChanged) {
              writeMessage({
                jsonrpc: '2.0',
                method: 'notifications/tools/list_changed',
                params: { _meta: meta },
              });
            }
          }, 60),
        );

        timers.push(
          setTimeout(() => {
            const updatedUri = honored.resourceSubscriptions?.[0];
            if (updatedUri != null) {
              writeMessage({
                jsonrpc: '2.0',
                method: 'notifications/resources/updated',
                params: { uri: updatedUri, _meta: meta },
              });
            }
          }, 120),
        );

        timers.push(
          setTimeout(() => {
            writeMessage({
              jsonrpc: '2.0',
              id: subscriptionId,
              result: { resultType: 'complete', _meta: meta },
            });
            if (!response.writableEnded) {
              response.end();
            }
          }, 180),
        );

        response.on('close', () => {
          for (const timer of timers) {
            clearTimeout(timer);
          }
        });
        return;
      }

      default: {
        json(response, 404, {
          jsonrpc: '2.0',
          id: body.id,
          error: { code: -32601, message: 'Method not found' },
        });
      }
    }
  });
});

server.listen(port, () => {
  console.log(
    `MCP subscriptions example server listening on http://localhost:${port}/mcp`,
  );
});
