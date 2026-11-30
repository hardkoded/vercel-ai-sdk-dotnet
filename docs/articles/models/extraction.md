# Extraction

Extraction models return typed values from text and files, such as an invoice number or a list of names. `Extract.ExtractAsync` runs them. It is experimental.

These examples use `scaledown/extract-1` through the [Vercel AI Gateway](vercel-ai-gateway.md). It supports `text` fields and `list` fields of `text` items.

## Text

<!-- snippet: extract-gateway-basic -->
<a id='snippet-extract-gateway-basic'></a>
```cs
var result = await Extract.ExtractAsync(
    new ExtractRequest
    {
        Model = GatewayProvider.Create().ExtractionModel("scaledown/extract-1"),
        State = "Invoice INV-2041 from Acme Corp. Contacts: Ana, Bo.",
        Fields = new Dictionary<string, ExtractionField>
        {
            ["invoiceNumber"] = new("text", DecisionInput.From("The invoice number")),
            ["vendor"] = new("text", DecisionInput.From("Company that issued the invoice")),
            ["contacts"] = new("list", DecisionInput.From("Contact names")) { Items = "text" },
        },
    }
);
```
<sup><a href='/examples/ExtractGatewayBasic/Program.cs#L14-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-extract-gateway-basic' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## PDF

Pass the document as a file part:

<!-- snippet: extract-gateway-document -->
<a id='snippet-extract-gateway-document'></a>
```cs
var result = await Extract.ExtractAsync(
    new ExtractRequest
    {
        Model = GatewayProvider.Create().ExtractionModel("scaledown/extract-1"),
        State = DecisionState.From([
            new DecisionFilePart(
                "application/pdf",
                FilePartInput.FromBytes(File.ReadAllBytes(path))
            ),
        ]),
        Fields = new Dictionary<string, ExtractionField>
        {
            ["vendor"] = new("text", DecisionInput.From("Company that issued the invoice")),
            ["total"] = new("text", DecisionInput.From("The invoice total")),
            ["lineItems"] = new("list", DecisionInput.From("Names of the line items"))
            {
                Items = "text",
            },
        },
    }
);
```
<sup><a href='/examples/ExtractGatewayDocument/Program.cs#L22-L44' title='Snippet source file'>snippet source</a> | <a href='#snippet-extract-gateway-document' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Run the examples

Set `AI_GATEWAY_API_KEY`, then run these from the repository root. The Gateway account needs a positive credit balance.

```bash
dotnet run --project examples/ExtractGatewayBasic
dotnet run --project examples/ExtractGatewayDocument
```

## Other providers

OpenAI, Anthropic, Google, and ScaleDown also create extraction models with `ExtractionModel(id)`. The [Extraction guide](../providers.md#extraction) lists the field types, answers, and errors.
