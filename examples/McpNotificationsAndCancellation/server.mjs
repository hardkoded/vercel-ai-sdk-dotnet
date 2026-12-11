import { createServer } from 'node:http';

const protocolVersion = '2026-07-28';
const port = Number(process.env.PORT ?? 3004);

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
            capabilities: { tools: {} },
            _meta: {
              'io.modelcontextprotocol/serverInfo': {
                name: 'ai-sdk-mcp-notifications-example',
                version: '1.0.0',
              },
            },
          },
        });
        return;
      }

      case 'tools/list': {
        const inputSchema = {
          type: 'object',
          properties: {},
          additionalProperties: false,
        };
        json(response, 200, {
          jsonrpc: '2.0',
          id: body.id,
          result: {
            resultType: 'complete',
            tools: [
              {
                name: 'notify-demo',
                description:
                  'Emits an in-band notification before returning its tool result.',
                inputSchema,
              },
              {
                name: 'slow-demo',
                description:
                  'Holds an SSE stream open until the client cancels the request.',
                inputSchema,
              },
            ],
          },
        });
        return;
      }

      case 'tools/call': {
        if (body.params?.name === 'notify-demo') {
          response.writeHead(200, { 'content-type': 'text/event-stream' });
          response.flushHeaders();

          const notification = {
            jsonrpc: '2.0',
            method: 'notifications/message',
            params: { level: 'info', data: 'Processing request...' },
          };
          response.write(
            `event: message\ndata: ${JSON.stringify(notification)}\n\n`,
          );

          const result = {
            jsonrpc: '2.0',
            id: body.id,
            result: {
              resultType: 'complete',
              content: [{ type: 'text', text: 'Completed notify-demo' }],
              isError: false,
            },
          };
          response.write(`event: message\ndata: ${JSON.stringify(result)}\n\n`);
          response.end();
          return;
        }

        if (body.params?.name === 'slow-demo') {
          response.writeHead(200, { 'content-type': 'text/event-stream' });
          response.flushHeaders();
          response.write(': keep-alive\n\n');

          response.on('close', () => {
            console.log('slow-demo: client closed SSE stream (cancelled)');
          });
          return;
        }

        json(response, 404, {
          jsonrpc: '2.0',
          id: body.id,
          error: { code: -32601, message: 'Unknown tool' },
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
    `MCP notifications & cancellation example server listening on http://localhost:${port}/mcp`,
  );
});
