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
        this.allowSearch = true;
        this.onClick = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            _this.onclick.emit(event);
        });
        this.onclick = new EventEmitter();
        this.searchClick = new EventEmitter();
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
    /**
     * @param {?} event
     * @return {?}
     */
    ToolbarComponent.prototype.onInput = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.searchClick.emit(event.value);
    };
    ToolbarComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-toolbar',
                    template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"\" class=\"searchcontainer\">\r\n    <input type=\"search\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button *ngIf=\"\r\n    buttonMapping[btn.rel.toLowerCase()] !== undefined && buttonMapping[btn.rel] !==''\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"resources[btn.rel.toLowerCase()]\" [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                    styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}"]
                }] }
    ];
    /** @nocollapse */
    ToolbarComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService }
    ]; };
    ToolbarComponent.propDecorators = {
        toolBarList: [{ type: Input }],
        allowSearch: [{ type: Input }],
        onclick: [{ type: Output }],
        searchClick: [{ type: Output }]
    };
    return ToolbarComponent;
}());
export { ToolbarComponent };
if (false) {
    /** @type {?} */
    ToolbarComponent.prototype.toolBarList;
    /** @type {?} */
    ToolbarComponent.prototype.allowSearch;
    /** @type {?} */
    ToolbarComponent.prototype.onclick;
    /** @type {?} */
    ToolbarComponent.prototype.searchClick;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3Rvb2xiYXIvdG9vbGJhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsSUFBSSxFQUFFLE1BQU0sV0FBVyxDQUFDO0FBQ2pDLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFJL0U7SUFhRSwwQkFBb0IsYUFBd0M7UUFBNUQsaUJBR0M7UUFIbUIsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBTm5ELGdCQUFXLEdBQUcsSUFBSSxDQUFDO1FBZ0I1QixZQUFPOzs7O1FBQUcsVUFBQyxLQUFhO1lBQ3RCLEtBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzNCLENBQUMsRUFBQTtRQVhDLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUMxQyxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELG1DQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxhQUFhLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsVUFBVSxDQUFDO1FBQ2pFLElBQUksQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDO0lBQzdELENBQUM7Ozs7O0lBTU0sa0NBQU87Ozs7SUFBZCxVQUFlLEtBQVU7UUFDdkIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3JDLENBQUM7O2dCQTdCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG9CQUFvQjtvQkFDOUIsODVCQUF1Qzs7aUJBRXhDOzs7O2dCQVZRLHlCQUF5Qjs7OzhCQVkvQixLQUFLOzhCQUNMLEtBQUs7MEJBQ0wsTUFBTTs4QkFDTixNQUFNOztJQXFCVCx1QkFBQztDQUFBLEFBOUJELElBOEJDO1NBekJZLGdCQUFnQjs7O0lBQzNCLHVDQUFtQzs7SUFDbkMsdUNBQTRCOztJQUM1QixtQ0FBd0M7O0lBQ3hDLHVDQUE0Qzs7SUFFNUMseUNBQXlDOztJQUN6QyxxQ0FBcUM7O0lBV3JDLG1DQUVDOzs7OztJQVpXLHlDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCdXR0b24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdG9vbGJhcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3Rvb2xiYXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3Rvb2xiYXIuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVG9vbGJhckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgdG9vbEJhckxpc3Q6IExpc3Q8QnV0dG9uPjtcclxuICBASW5wdXQoKSBhbGxvd1NlYXJjaCA9IHRydWU7XHJcbiAgQE91dHB1dCgpIG9uY2xpY2s6IEV2ZW50RW1pdHRlcjxCdXR0b24+O1xyXG4gIEBPdXRwdXQoKSBzZWFyY2hDbGljazogRXZlbnRFbWl0dGVyPHN0cmluZz47XHJcblxyXG4gIGJ1dHRvbk1hcHBpbmc6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgcmVzb3VyY2VzOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnU2VydmljZTogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgdGhpcy5vbmNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxCdXR0b24+KCk7XHJcbiAgICB0aGlzLnNlYXJjaENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuYnV0dG9uTWFwcGluZyA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlLkJ1dHRvbkljb247XHJcbiAgICB0aGlzLnJlc291cmNlcyA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gIH1cclxuXHJcbiAgb25DbGljayA9IChldmVudDogQnV0dG9uKSA9PiB7XHJcbiAgICB0aGlzLm9uY2xpY2suZW1pdChldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25JbnB1dChldmVudDogYW55KSB7XHJcbiAgICB0aGlzLnNlYXJjaENsaWNrLmVtaXQoZXZlbnQudmFsdWUpO1xyXG4gIH1cclxufVxyXG4iXX0=