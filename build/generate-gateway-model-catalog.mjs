// Fills the generated block of src/Vercel.AI/Gateway/GatewayModelCatalog.cs from the upstream
// `gatewayModelDefinitions` in packages/gateway/src/gateway-model-catalog.ts.
// Usage: node build/generate-gateway-model-catalog.mjs [path-to-upstream-gateway-model-catalog.ts]
// Run `dotnet csharpier format .` afterwards.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const BEGIN = '// BEGIN GENERATED GATEWAY MODEL DEFINITIONS';
const END = '// END GENERATED GATEWAY MODEL DEFINITIONS';
const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const upstream =
  process.argv[2] ?? '/home/user/ai/packages/gateway/src/gateway-model-catalog.ts';
const target = path.join(root, 'src/Vercel.AI/Gateway/GatewayModelCatalog.cs');

const src = fs.readFileSync(upstream, 'utf8');
const a = src.indexOf(BEGIN);
const b = src.indexOf(END);
if (a < 0 || b < a) throw new Error('markers not found upstream');
const js = src
  .slice(a + BEGIN.length, b)
  .replace(/\} as const satisfies[^;]*;/, '};')
  .replace('export const gatewayModelDefinitions =', 'return ');
const defs = new Function(js)();

const cs = s => JSON.stringify(s);
const pascal = s => s[0].toUpperCase() + s.slice(1);
const enumName = {
  'flex+priority': 'FlexAndPriority',
  flex: 'Flex',
  priority: 'Priority',
  none: 'None',
  batch: 'Batch',
  fast: 'Fast',
  free: 'Free',
  anthropic: 'Anthropic',
  alibaba: 'Alibaba',
  openai: 'OpenAI',
};
const cap = v =>
  v === true
    ? 'ModelCapability.Supported'
    : v === false
      ? 'ModelCapability.Unsupported'
      : v === 'unknown'
        ? 'ModelCapability.Unknown'
        : `ModelCapability.When(${cs(v.condition)})`;

function spec(s) {
  const p = [`Providers = [${s.providers.map(cs).join(', ')}]`];
  if (s.variant !== undefined) p.push(`Variant = GatewayModelVariant.${enumName[s.variant]}`);
  if (s.reasoning !== undefined) p.push(`Reasoning = ${s.reasoning}`);
  if (s.fast !== undefined) p.push(`Fast = ${s.fast}`);
  if (s.tiers !== undefined)
    p.push(
      `Tiers = new Dictionary<string, ServiceTierSupport> { ${Object.entries(s.tiers)
        .map(([k, v]) => `[${cs(k)}] = ServiceTierSupport.${enumName[v]}`)
        .join(', ')} }`,
    );
  if (s.autoCache !== undefined) p.push(`AutoCache = AutoCacheKind.${enumName[s.autoCache]}`);
  for (const k of [
    'geminiInteractions',
    'bedrockMantle',
    'bedrockAnthropic',
    'vertexAnthropic',
    'vertexMaas',
    'vertexXai',
    'azureDeepSeek',
    'azureMai',
    'azureTypesafe',
    'openaiLive',
  ])
    if (s[k] !== undefined) p.push(`${pascal(k)} = ${s[k]}`);
  if (s.overrides !== undefined)
    p.push(
      `Overrides = new Dictionary<string, IReadOnlyDictionary<string, ModelCapability>> { ${Object.entries(
        s.overrides,
      )
        .map(
          ([ns, o]) =>
            `[${cs(ns)}] = new Dictionary<string, ModelCapability> { ${Object.entries(o)
              .map(([k, v]) => `[${cs(k)}] = ${cap(v)}`)
              .join(', ')} }`,
        )
        .join(', ')} }`,
    );
  const known = new Set([
    'providers', 'variant', 'reasoning', 'fast', 'tiers', 'autoCache', 'overrides',
    'geminiInteractions', 'bedrockMantle', 'bedrockAnthropic', 'vertexAnthropic', 'vertexMaas',
    'vertexXai', 'azureDeepSeek', 'azureMai', 'azureTypesafe', 'openaiLive',
  ]);
  for (const k of Object.keys(s)) if (!known.has(k)) throw new Error(`unmapped spec key ${k}`);
  return `new() { ${p.join(', ')} }`;
}

const lines = [];
for (const [type, models] of Object.entries(defs)) {
  lines.push(`            [GatewayModelType.${pascal(type)}] = new Dictionary<string, GatewayModelRowSpec>`);
  lines.push('            {');
  for (const id of Object.keys(models).sort())
    lines.push(`                [${cs(id)}] = ${spec(models[id])},`);
  lines.push('            },');
}

const block = [
  BEGIN,
  '    /// <summary>',
  '    /// Per-model Gateway routing and option specifications, grouped by model type. Maps to <c>gatewayModelDefinitions</c>.',
  '    /// </summary>',
  '    internal static readonly IReadOnlyDictionary<',
  '        GatewayModelType,',
  '        IReadOnlyDictionary<string, GatewayModelRowSpec>',
  '    > Definitions = new Dictionary<',
  '        GatewayModelType,',
  '        IReadOnlyDictionary<string, GatewayModelRowSpec>',
  '    >',
  '    {',
  ...lines,
  '    };',
  '    ' + END,
].join('\n');

const existing = fs.readFileSync(target, 'utf8');
const s = existing.indexOf(BEGIN);
const e = existing.indexOf(END);
if (s < 0 || e < s) throw new Error('markers not found in target');
const lineStart = existing.lastIndexOf('\n', s) + 1;
fs.writeFileSync(target, existing.slice(0, lineStart) + '    ' + block + existing.slice(e + END.length));
console.log('wrote', Object.values(defs).reduce((n, m) => n + Object.keys(m).length, 0), 'models');
