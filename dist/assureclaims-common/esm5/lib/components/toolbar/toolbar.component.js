/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/toolbar/toolbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { List } from 'immutable';
import { Component, Input, Output, EventEmitter } from '@angular/core';
var ToolbarComponent = /** @class */ (function () {
    function ToolbarComponent(configService) {
        var _this = this;
        this.configService = configService;
        this.onClick = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            _this.onclick.emit(event);
        });
        this.onclick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ToolbarComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.buttonMapping = this.configService.configservice.ButtonIcon;
        this.resources = this.configService.configservice.Resource;
    };
    ToolbarComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-toolbar',
                    template: "<ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n  <assureclaims-common-button *ngIf=\"\r\n  buttonMapping[btn.rel.toLowerCase()] !== undefined && buttonMapping[btn.rel] !==''\"\r\n    [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n    [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n    [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n    [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n    [title]=\"resources[btn.rel.toLowerCase()]\" [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n  </assureclaims-common-button>\r\n</ng-container>\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    ToolbarComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
    ToolbarComponent.propDecorators = {
        toolBarList: [{ type: Input }],
        onclick: [{ type: Output }]
    };
    return ToolbarComponent;
}());
export { ToolbarComponent };
if (false) {
    /** @type {?} */
    ToolbarComponent.prototype.toolBarList;
    /** @type {?} */
    ToolbarComponent.prototype.onclick;
    /** @type {?} */
    ToolbarComponent.prototype.buttonMapping;
    /** @type {?} */
    ToolbarComponent.prototype.resources;
    /** @type {?} */
    ToolbarComponent.prototype.onClick;
    /**
     * @type {?}
     * @private
     */
    ToolbarComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdG9vbGJhci90b29sYmFyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUkvRTtJQVdFLDBCQUFvQixhQUF3QztRQUE1RCxpQkFFQztRQUZtQixrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFTNUQsWUFBTzs7OztRQUFHLFVBQUMsS0FBYTtZQUN0QixLQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUMzQixDQUFDLEVBQUE7UUFWQyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDNUMsQ0FBQzs7OztJQUVELG1DQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxhQUFhLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsVUFBVSxDQUFDO1FBQ2pFLElBQUksQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDO0lBQzdELENBQUM7O2dCQWxCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLDZCQUE2QjtvQkFDdkMsMnNCQUF1Qzs7aUJBRXhDOzs7O2dCQVZRLHlCQUF5Qjs7OzhCQVkvQixLQUFLOzBCQUNMLE1BQU07O0lBZ0JULHVCQUFDO0NBQUEsQUF2QkQsSUF1QkM7U0FsQlksZ0JBQWdCOzs7SUFDM0IsdUNBQW1DOztJQUNuQyxtQ0FBd0M7O0lBRXhDLHlDQUF5Qzs7SUFDekMscUNBQXFDOztJQVVyQyxtQ0FFQzs7Ozs7SUFYVyx5Q0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQnV0dG9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXRvb2xiYXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi90b29sYmFyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90b29sYmFyLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFRvb2xiYXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIHRvb2xCYXJMaXN0OiBMaXN0PEJ1dHRvbj47XHJcbiAgQE91dHB1dCgpIG9uY2xpY2s6IEV2ZW50RW1pdHRlcjxCdXR0b24+O1xyXG5cclxuICBidXR0b25NYXBwaW5nOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHJlc291cmNlczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMub25jbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8QnV0dG9uPigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmJ1dHRvbk1hcHBpbmcgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5CdXR0b25JY29uO1xyXG4gICAgdGhpcy5yZXNvdXJjZXMgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoZXZlbnQ6IEJ1dHRvbikgPT4ge1xyXG4gICAgdGhpcy5vbmNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxufVxyXG4iXX0=