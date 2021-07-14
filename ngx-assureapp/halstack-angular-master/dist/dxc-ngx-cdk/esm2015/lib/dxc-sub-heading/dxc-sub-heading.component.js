import { Component, Input } from '@angular/core';
export class DxcSubHeadingComponent {
    constructor() {
        this.assistiveTextPosition = 'right';
    }
    ngOnInit() {
    }
}
DxcSubHeadingComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-sub-heading',
                template: "<div *ngIf=\"relationicon\" class=\"row ml-0 mr-0  pt-1 pb-1 codrelhdrbg\" tabindex=\"0\" attr.aria-label=\"{{heading + ' '+ relation + ' '+ subheading + 'assistiveText'}}\">\r\n  <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n    role=\"img\">play_circle_filled</mat-icon>\r\n  <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n    {{heading}}\r\n    {{relation}}\r\n  </h6>\r\n  <span class=\"mt-2\">\r\n    <mat-icon class=\"mat-icon material-icons notranslate mat-icon-no-color\" role=\"img\" aria-hidden=\"true\">\r\n      {{relationicon}}</mat-icon>\r\n  </span>\r\n  <h6 class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\"> {{subheading}}</h6>\r\n  <span class=\"label-help-container\" *ngIf=\"assistiveText\">\r\n    <sup role=\"info\" class=\"icon-dxc-wrapper\" id=\"info_lbl_autoPopulateDpt\">\r\n        <mat-icon role=\"img\" class=\"mat-icon mat-tooltip-trigger material-icons infoicon label-icon mat-icon-no-color\"\r\n        aria-hidden=\"true\" [matTooltip]=\"assistiveText\" [matTooltipPosition]=\"assistiveTextPosition\">\r\n        info\r\n      </mat-icon>\r\n    </sup>\r\n  </span>\r\n</div>\r\n<div *ngIf=\"!relationicon\" class=\"row ml-0 mr-0 pt-1 pb-2 codrelhdrbg\" attr.aria-label=\"{{heading + ' '+ relation + ' '+ subheading + 'assistiveText'}}\">\r\n  <mat-icon class=\"mat-icon material-icons mat-icon-no-color notranslate topBarIcons ml-2 mt-0 mb-1 mr-2 purple-text\"\r\n    role=\"img\">play_circle_filled</mat-icon>\r\n  <h6 id=\"lbl_scriptModel\" class=\"mb-0 font-weight-bold mt-2 mr-2 ml-2\" tabindex=\"0\" role=\"heading\">\r\n    {{heading}} {{relation}}\r\n  </h6>\r\n  <span class=\"label-help-container\" *ngIf=\"assistiveText\">\r\n    <sup role=\"info\" class=\"icon-dxc-wrapper\" id=\"info_lbl_autoPopulateDpt\">\r\n      <mat-icon role=\"img\" class=\"mat-icon mat-tooltip-trigger material-icons infoicon label-icon mat-icon-no-color\"\r\n        aria-hidden=\"true\" [matTooltip]=\"assistiveText\" [matTooltipPosition]=\"assistiveTextPosition\">\r\n        info\r\n      </mat-icon>\r\n    </sup>\r\n  </span>\r\n</div>\r\n",
                styles: [".purple-text{color:#6f2c91;font-size:2rem}.codrelhdrbg{background:#d9d9d9}.codeRelMaparrow .mat-icon{position:relative;top:.3rem}"]
            },] }
];
DxcSubHeadingComponent.ctorParameters = () => [];
DxcSubHeadingComponent.propDecorators = {
    heading: [{ type: Input }],
    relation: [{ type: Input }],
    relationicon: [{ type: Input }],
    subheading: [{ type: Input }],
    assistiveText: [{ type: Input }],
    assistiveTextPosition: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN1Yi1oZWFkaW5nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXN1Yi1oZWFkaW5nL2R4Yy1zdWItaGVhZGluZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQStDLE1BQU0sZUFBZSxDQUFDO0FBT3RHLE1BQU0sT0FBTyxzQkFBc0I7SUFRakM7UUFEUywwQkFBcUIsR0FBRyxPQUFPLENBQUM7SUFDekIsQ0FBQztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7O1lBaEJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsaUJBQWlCO2dCQUMzQixvc0VBQStDOzthQUVoRDs7OztzQkFHRSxLQUFLO3VCQUNMLEtBQUs7MkJBQ0wsS0FBSzt5QkFDTCxLQUFLOzRCQUNMLEtBQUs7b0NBQ0wsS0FBSyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc3ViLWhlYWRpbmcnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtc3ViLWhlYWRpbmcuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1zdWItaGVhZGluZy5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTdWJIZWFkaW5nQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgQElucHV0KCkgaGVhZGluZzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlbGF0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcmVsYXRpb25pY29uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc3ViaGVhZGluZzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBhc3Npc3RpdmVUZXh0UG9zaXRpb24gPSAncmlnaHQnO1xyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbn1cclxuIl19