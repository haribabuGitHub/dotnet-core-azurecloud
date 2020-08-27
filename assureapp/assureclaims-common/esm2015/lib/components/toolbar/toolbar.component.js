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
                template: "<ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n  <assureclaims-common-button *ngIf=\"\r\n  buttonMapping[btn.rel] !== undefined && buttonMapping[btn.rel] !==''\"\r\n    [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n    [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n    [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n    [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\" [title]=\"btn.title\"\r\n    [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\"></assureclaims-common-button>\r\n</ng-container>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdG9vbGJhci90b29sYmFyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBQyxNQUFNLGVBQWUsQ0FBQztBQVM5RSxNQUFNLE9BQU8sZ0JBQWdCOzs7O0lBTTNCLFlBQW9CLGFBQXdDO1FBQXhDLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQVE1RCxZQUFPOzs7O1FBQUcsQ0FBQyxLQUFhLEVBQUUsRUFBRTtZQUMxQixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUMzQixDQUFDLEVBQUE7UUFUQyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDNUMsQ0FBQzs7OztJQUVELFFBQVE7UUFDTixJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLFVBQVUsQ0FBQztJQUNuRSxDQUFDOzs7WUFqQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSw2QkFBNkI7Z0JBQ3ZDLGdxQkFBdUM7O2FBRXhDOzs7O1lBVlEseUJBQXlCOzs7MEJBWS9CLEtBQUs7c0JBQ0wsTUFBTTs7OztJQURQLHVDQUFtQzs7SUFDbkMsbUNBQXdDOztJQUV4Qyx5Q0FBeUM7O0lBVXpDLG1DQUVDOzs7OztJQVZXLHlDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlcn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJ1dHRvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi10b29sYmFyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdG9vbGJhci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdG9vbGJhci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUb29sYmFyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB0b29sQmFyTGlzdDogTGlzdDxCdXR0b24+O1xyXG4gIEBPdXRwdXQoKSBvbmNsaWNrOiBFdmVudEVtaXR0ZXI8QnV0dG9uPjtcclxuXHJcbiAgYnV0dG9uTWFwcGluZzogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWdTZXJ2aWNlOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLm9uY2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPEJ1dHRvbj4oKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5idXR0b25NYXBwaW5nID0gdGhpcy5jb25maWdTZXJ2aWNlLmNvbmZpZ3NlcnZpY2UuQnV0dG9uSWNvbjtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoZXZlbnQ6IEJ1dHRvbikgPT4ge1xyXG4gICAgdGhpcy5vbmNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxufVxyXG4iXX0=