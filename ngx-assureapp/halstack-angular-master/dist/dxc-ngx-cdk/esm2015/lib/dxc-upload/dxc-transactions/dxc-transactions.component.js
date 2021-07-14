import { Component, Input } from "@angular/core";
export class DxcTransactionsComponent {
    constructor() {
        this.filesSummary = [];
    }
    ngOnInit() { }
    ngOnChanges() { }
}
DxcTransactionsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-transactions",
                template: "<div class=\"header\">\r\n  <span class=\"uploadedLabel\">Files uploaded</span>\r\n  <span class=\"successCount\"\r\n    ><span>{{ successfulCount }}</span> documents uploaded in total</span\r\n  >\r\n</div>\r\n<div *ngFor=\"let file of filesSummary; index as i\" class=\"filesSummary\">\r\n  <dxc-transaction\r\n    matTooltip=\"{{ file.errorMessage }}\"\r\n    [file]=\"file\"\r\n    id=\"i\"\r\n  ></dxc-transaction>\r\n</div>\r\n",
                styles: [":host{overflow-y:auto;padding:46px 0 20px 65px;width:35%}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--upload-scrollBarTrackColor);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--upload-scrollBarThumbColor);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:flex;flex-direction:column}:host .header .uploadedLabel{color:rgba(0,0,0,.8705882352941177);font:20px var(--fontFamily);letter-spacing:.26px;margin-bottom:4px}:host .header .successCount{color:var(--upload-fontColor);font-size:12px}:host .header .successCount span{font-weight:700}"]
            },] }
];
DxcTransactionsComponent.propDecorators = {
    filesSummary: [{ type: Input }],
    successfulCount: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLXRyYW5zYWN0aW9ucy9keGMtdHJhbnNhY3Rpb25zLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFhLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU01RCxNQUFNLE9BQU8sd0JBQXdCO0lBTHJDO1FBTVcsaUJBQVksR0FBRyxFQUFFLENBQUM7SUFNN0IsQ0FBQztJQUhRLFFBQVEsS0FBSSxDQUFDO0lBRWIsV0FBVyxLQUFVLENBQUM7OztZQVg5QixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGtCQUFrQjtnQkFDNUIsNmJBQWdEOzthQUVqRDs7OzJCQUVFLEtBQUs7OEJBQ0wsS0FBSyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25DaGFuZ2VzLCBJbnB1dCB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10cmFuc2FjdGlvbnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXRyYW5zYWN0aW9ucy5jb21wb25lbnQuc2Nzc1wiXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RyYW5zYWN0aW9uc0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQElucHV0KCkgZmlsZXNTdW1tYXJ5ID0gW107XHJcbiAgQElucHV0KCkgc3VjY2Vzc2Z1bENvdW50O1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG59XHJcbiJdfQ==