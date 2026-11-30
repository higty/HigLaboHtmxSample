import { HigLaboJson } from "../HigLabo/HigLaboJson.js";

export class SampleApp {
    public initialize() {
        new HigLaboJson().initialize();
        document.addEventListener("htmx:config:request", (event: CustomEvent) => {
            const request = event.detail.ctx.request;
            if (request.method === "GET") { return; }
            const token = document.querySelector<HTMLMetaElement>("meta[name='csrf-token']")?.content;
            if (token) {
                request.headers["RequestVerificationToken"] = token;
            }
        });
    }
}
new SampleApp().initialize();
