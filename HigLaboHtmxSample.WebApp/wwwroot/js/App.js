import { HigLaboJson } from "../HigLabo/HigLaboJson.js";
import { ItemGroup } from "../HigLabo/ItemGroup.js";
import { ClassInvoker } from "../HigLabo/ClassInvoker.js";
export class SampleApp {
    higLaboJson = new HigLaboJson();
    itemGroup = new ItemGroup();
    initialize() {
        this.higLaboJson.initialize();
        this.itemGroup.initialize();
        const invoker = new ClassInvoker();
        invoker.addClass("SampleApp", this);
        invoker.addClass("ItemGroup", this.itemGroup);
        invoker.initialize();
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
    previewJson(selector) {
        const panel = document.querySelector(selector);
        const output = panel?.querySelector("[json-preview]");
        if (!panel || !output) {
            return;
        }
        const parameter = this.higLaboJson.Parse(panel, "this");
        output.textContent = JSON.stringify(parameter, null, 2);
    }
}
new SampleApp().initialize();
//# sourceMappingURL=App.js.map