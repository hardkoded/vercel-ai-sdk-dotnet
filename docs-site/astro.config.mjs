// @ts-check
import { defineConfig } from "astro/config";
import starlight from "@astrojs/starlight";
import { satteri } from "@astrojs/markdown-satteri";
import { baseLinksPlugin } from "./src/base-links.mjs";
import { siteBase, siteOrigin } from "./site.mjs";
import apiSidebar from "./src/generated/api-sidebar.json";

// https://astro.build/config
export default defineConfig({
    site: siteOrigin,
    base: siteBase,
    trailingSlash: "always",
    markdown: {
        processor: satteri({
            mdastPlugins: [baseLinksPlugin()],
        }),
    },
    integrations: [
        starlight({
            title: "Vercel AI SDK for .NET",
            description:
                "Unofficial community port of the Vercel AI SDK for server applications. Not an official Vercel product.",
            logo: {
                src: "./src/assets/logo.png",
                alt: "Hardkoded",
            },
            favicon: "/favicon.png",
            customCss: [
                "@fontsource/inter/400.css",
                "@fontsource/inter/500.css",
                "@fontsource/inter/600.css",
                "@fontsource/inter/700.css",
                "@fontsource/dm-mono/400.css",
                "./src/styles/custom.css",
            ],
            expressiveCode: {
                themes: ["github-light", "github-dark"],
                useStarlightDarkModeSwitch: true,
                useStarlightUiThemeColors: true,
            },
            social: [
                { icon: "github", label: "GitHub", href: "https://github.com/hardkoded/vercel-ai-sdk-dotnet" },
            ],
            editLink: {
                baseUrl: "https://github.com/hardkoded/vercel-ai-sdk-dotnet/edit/main/docs-site/",
            },
            credits: false,
            components: {
                Footer: "./src/components/Footer.astro",
                Head: "./src/components/Head.astro",
            },
            sidebar: [
                { label: "Docs", slug: "docs" },
                {
                    label: "Guides",
                    items: [
                        { label: "Quickstart", slug: "quickstart" },
                        { label: "Tools", slug: "tools" },
                        { label: "Async tools", slug: "async-tools" },
                        { label: "Compaction", slug: "compaction" },
                        { label: "Speech", slug: "speech" },
                        { label: "Streaming", slug: "streaming" },
                        { label: "Providers", slug: "providers" },
                        { label: "Auto Routing", slug: "auto-routing" },
                        { label: "Gateway webhooks", slug: "gateway-webhooks" },
                        { label: "TypeSafe", slug: "typesafe-ai" },
                        { label: "ScaleDown", slug: "scaledown" },
                        { label: "Realtime", slug: "realtime" },
                        { label: "Parallel", slug: "parallel" },
                    ],
                },
                {
                    label: "Models",
                    collapsed: true,
                    items: [{ autogenerate: { directory: "models" } }],
                },
                {
                    label: "Releases",
                    items: [
                        { label: "Overview", slug: "releases" },
                        { label: "v0.11.0", slug: "releases/v0-11-0" },
                        { label: "v0.10.0", slug: "releases/v0-10-0" },
                        { label: "v0.8.0", slug: "releases/v0-8-0" },
                        { label: "v0.7.0", slug: "releases/v0-7-0" },
                        { label: "v0.6.0", slug: "releases/v0-6-0" },
                        { label: "v0.5.0", slug: "releases/v0-5-0" },
                        { label: "v0.4.0", slug: "releases/v0-4-0" },
                    ],
                },
                {
                    label: "API",
                    collapsed: true,
                    items: apiSidebar,
                },
            ],
        }),
    ],
});
