// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data/invoice.pdf");
if (!File.Exists(path))
{
    Console.WriteLine("Pass the path of a PDF file to run this example.");
    return;
}

#region extract-gateway-document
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
#endregion

foreach (var answer in result.Answers)
{
    var value = answer.Value.Text
        ?? (answer.Value.TextItems == null ? "null" : string.Join(", ", answer.Value.TextItems));
    Console.WriteLine($"{answer.Key}: {answer.Value.Type} = {value}");
}

Console.WriteLine(
    "Usage: " + result.Usage.InputTokens + " in, " + result.Usage.OutputTokens + " out"
);
