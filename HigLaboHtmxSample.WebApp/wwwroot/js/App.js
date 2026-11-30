import { HigLaboJson } from "../HigLabo/HigLaboJson.js";
export class SampleApp {
    initialize() {
        new HigLaboJson().initialize();
        document.addEventListener("htmx:config:request", (event) => {
            const request = event.detail.ctx.request;
            if (request.method === "GET") {
                return;
            }
            const token = document.querySelector("meta[name='csrf-token']")?.content;
            if (token) {
                request.headers["RequestVerificationToken"] = token;
            }
        });
    }
}
new SampleApp().initialize();
//# sourceMappingURL=App.js.map