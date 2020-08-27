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
    };
    ToolbarComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-toolbar',
                    template: "<ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n  <assureclaims-common-button *ngIf=\"\r\n  buttonMapping[btn.rel] !== undefined && buttonMapping[btn.rel] !==''\"\r\n    [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n    [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n    [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n    [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\" [title]=\"btn.title\"\r\n    [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\"></assureclaims-common-button>\r\n</ng-container>\r\n",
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
    ToolbarComponent.prototype.onClick;
    /**
     * @type {?}
     * @private
     */
    ToolbarComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdG9vbGJhci90b29sYmFyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBQyxNQUFNLGVBQWUsQ0FBQztBQUk5RTtJQVdFLDBCQUFvQixhQUF3QztRQUE1RCxpQkFFQztRQUZtQixrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFRNUQsWUFBTzs7OztRQUFHLFVBQUMsS0FBYTtZQUN0QixLQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUMzQixDQUFDLEVBQUE7UUFUQyxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDNUMsQ0FBQzs7OztJQUVELG1DQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxhQUFhLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsVUFBVSxDQUFDO0lBQ25FLENBQUM7O2dCQWpCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLDZCQUE2QjtvQkFDdkMsZ3FCQUF1Qzs7aUJBRXhDOzs7O2dCQVZRLHlCQUF5Qjs7OzhCQVkvQixLQUFLOzBCQUNMLE1BQU07O0lBZVQsdUJBQUM7Q0FBQSxBQXRCRCxJQXNCQztTQWpCWSxnQkFBZ0I7OztJQUMzQix1Q0FBbUM7O0lBQ25DLG1DQUF3Qzs7SUFFeEMseUNBQXlDOztJQVV6QyxtQ0FFQzs7Ozs7SUFWVyx5Q0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXJ9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCdXR0b24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdG9vbGJhcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3Rvb2xiYXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3Rvb2xiYXIuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVG9vbGJhckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgdG9vbEJhckxpc3Q6IExpc3Q8QnV0dG9uPjtcclxuICBAT3V0cHV0KCkgb25jbGljazogRXZlbnRFbWl0dGVyPEJ1dHRvbj47XHJcblxyXG4gIGJ1dHRvbk1hcHBpbmc6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnU2VydmljZTogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgdGhpcy5vbmNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxCdXR0b24+KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuYnV0dG9uTWFwcGluZyA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlLkJ1dHRvbkljb247XHJcbiAgfVxyXG5cclxuICBvbkNsaWNrID0gKGV2ZW50OiBCdXR0b24pID0+IHtcclxuICAgIHRoaXMub25jbGljay5lbWl0KGV2ZW50KTtcclxuICB9XHJcbn1cclxuIl19