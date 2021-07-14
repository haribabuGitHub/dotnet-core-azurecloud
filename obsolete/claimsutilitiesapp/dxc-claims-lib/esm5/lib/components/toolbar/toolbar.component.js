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
        // ngOnChanges(changes: SimpleChanges){
        //   if (changes.toolBarList && (!changes.toolBarList.isFirstChange &&
        //     (changes.toolBarList.currentValue !==)
        // }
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
        // this.buttonMapping = this.configService.configservice.ButtonIcon;
        // this.resources = this.configService.configservice.Resource;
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
        this.searchClick.emit(event.target.value);
    };
    ToolbarComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-toolbar',
                    template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"Search\" class=\"searchcontainer mr-1\" *ngIf=\"allowSearch\">\r\n    <input type=\"search\" autocomplete=\"off\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button\r\n      *ngIf=\"\r\n    configService.configservice.ButtonIcon[btn.rel.toLowerCase()] !== undefined &&\r\n    configService.configservice.ButtonIcon[btn.rel] !=='' && !btn.hidden\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\"\r\n      [iconname]=\"configService.configservice.ButtonIcon[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                    styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}@media only screen and (max-width:600px){#search-1 input[type=search]:focus{width:200px}}"]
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
    /** @type {?} */
    ToolbarComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3Rvb2xiYXIvdG9vbGJhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsSUFBSSxFQUFFLE1BQU0sV0FBVyxDQUFDO0FBQ2pDLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBSTlGO0lBYUUsMEJBQW1CLGFBQXdDO1FBQTNELGlCQUdDO1FBSGtCLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQU5sRCxnQkFBVyxHQUFHLElBQUksQ0FBQzs7Ozs7UUFxQjVCLFlBQU87Ozs7UUFBRyxVQUFDLEtBQWE7WUFDdEIsS0FBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDM0IsQ0FBQyxFQUFBO1FBaEJDLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUMxQyxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELG1DQUFROzs7SUFBUjtRQUNFLG9FQUFvRTtRQUNwRSw4REFBOEQ7SUFDaEUsQ0FBQzs7Ozs7SUFXTSxrQ0FBTzs7OztJQUFkLFVBQWUsS0FBVTtRQUN2QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzVDLENBQUM7O2dCQWxDRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG9CQUFvQjtvQkFDOUIsa21DQUF1Qzs7aUJBRXhDOzs7O2dCQVZRLHlCQUF5Qjs7OzhCQVkvQixLQUFLOzhCQUNMLEtBQUs7MEJBQ0wsTUFBTTs4QkFDTixNQUFNOztJQTBCVCx1QkFBQztDQUFBLEFBbkNELElBbUNDO1NBOUJZLGdCQUFnQjs7O0lBQzNCLHVDQUFtQzs7SUFDbkMsdUNBQTRCOztJQUM1QixtQ0FBd0M7O0lBQ3hDLHVDQUE0Qzs7SUFFNUMseUNBQXlDOztJQUN6QyxxQ0FBcUM7O0lBZ0JyQyxtQ0FFQzs7SUFqQlcseUNBQStDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJ1dHRvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10b29sYmFyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdG9vbGJhci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdG9vbGJhci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUb29sYmFyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB0b29sQmFyTGlzdDogTGlzdDxCdXR0b24+O1xyXG4gIEBJbnB1dCgpIGFsbG93U2VhcmNoID0gdHJ1ZTtcclxuICBAT3V0cHV0KCkgb25jbGljazogRXZlbnRFbWl0dGVyPEJ1dHRvbj47XHJcbiAgQE91dHB1dCgpIHNlYXJjaENsaWNrOiBFdmVudEVtaXR0ZXI8c3RyaW5nPjtcclxuXHJcbiAgYnV0dG9uTWFwcGluZzogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICByZXNvdXJjZXM6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgY29uc3RydWN0b3IocHVibGljIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMub25jbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8QnV0dG9uPigpO1xyXG4gICAgdGhpcy5zZWFyY2hDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICAvLyB0aGlzLmJ1dHRvbk1hcHBpbmcgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5CdXR0b25JY29uO1xyXG4gICAgLy8gdGhpcy5yZXNvdXJjZXMgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICB9XHJcblxyXG4gIC8vIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpe1xyXG4gIC8vICAgaWYgKGNoYW5nZXMudG9vbEJhckxpc3QgJiYgKCFjaGFuZ2VzLnRvb2xCYXJMaXN0LmlzRmlyc3RDaGFuZ2UgJiZcclxuICAvLyAgICAgKGNoYW5nZXMudG9vbEJhckxpc3QuY3VycmVudFZhbHVlICE9PSlcclxuICAvLyB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoZXZlbnQ6IEJ1dHRvbikgPT4ge1xyXG4gICAgdGhpcy5vbmNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uSW5wdXQoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==