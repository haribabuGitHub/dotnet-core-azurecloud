/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/toolbar/toolbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class ToolbarComponent {
    /**
     * @param {?} configService
     */
    constructor(configService) {
        this.configService = configService;
        this.onClick = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.onclick.emit(event);
        });
        this.onclick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.buttonMapping = this.configService.configservice.ButtonIcon;
    }
}
ToolbarComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-toolbar',
                template: "<ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\n  <assureclaims-common-button [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\n    [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\n    [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\n    [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\" [title]=\"btn.title\"\n    [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\"></assureclaims-common-button>\n</ng-container>\n",
                styles: [""]
            }] }
];
/** @nocollapse */
ToolbarComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
ToolbarComponent.propDecorators = {
    toolBarList: [{ type: Input }],
    onclick: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    ToolbarComponent.prototype.toolBarList;
    /** @type {?} */
    ToolbarComponent.prototype.onclick;
    /** @type {?} */
    ToolbarComponent.prototype.buttonMapping;
    /** @type {?} */
    ToolbarComponent.prototype.onClick;
    /**
     * @type {?}
     * @private
     */
    ToolbarComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdG9vbGJhci90b29sYmFyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBQyxNQUFNLGVBQWUsQ0FBQztBQVM5RSxNQUFNLE9BQU8sZ0JBQWdCOzs7O0lBTTNCLFlBQW9CLGFBQXdDO1FBQXhDLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQVE1RCxZQUFPOzs7O1FBQUcsQ0FBQyxLQUFhLEVBQUUsRUFBRTtZQUMxQixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUMzQixDQUFDLEVBQUE7UUFUQyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDNUMsQ0FBQzs7OztJQUVELFFBQVE7UUFDTixJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLFVBQVUsQ0FBQztJQUNuRSxDQUFDOzs7WUFqQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSw2QkFBNkI7Z0JBQ3ZDLHNqQkFBdUM7O2FBRXhDOzs7O1lBVlEseUJBQXlCOzs7MEJBWS9CLEtBQUs7c0JBQ0wsTUFBTTs7OztJQURQLHVDQUFtQzs7SUFDbkMsbUNBQXdDOztJQUV4Qyx5Q0FBeUM7O0lBVXpDLG1DQUVDOzs7OztJQVZXLHlDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IEJ1dHRvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xuXG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdG9vbGJhcicsXG4gIHRlbXBsYXRlVXJsOiAnLi90b29sYmFyLmNvbXBvbmVudC5odG1sJyxcbiAgc3R5bGVVcmxzOiBbJy4vdG9vbGJhci5jb21wb25lbnQuc2NzcyddXG59KVxuZXhwb3J0IGNsYXNzIFRvb2xiYXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xuICBASW5wdXQoKSB0b29sQmFyTGlzdDogTGlzdDxCdXR0b24+O1xuICBAT3V0cHV0KCkgb25jbGljazogRXZlbnRFbWl0dGVyPEJ1dHRvbj47XG5cbiAgYnV0dG9uTWFwcGluZzogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcblxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcbiAgICB0aGlzLm9uY2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPEJ1dHRvbj4oKTtcbiAgfVxuXG4gIG5nT25Jbml0KCkge1xuICAgIHRoaXMuYnV0dG9uTWFwcGluZyA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlLkJ1dHRvbkljb247XG4gIH1cblxuICBvbkNsaWNrID0gKGV2ZW50OiBCdXR0b24pID0+IHtcbiAgICB0aGlzLm9uY2xpY2suZW1pdChldmVudCk7XG4gIH1cbn1cbiJdfQ==