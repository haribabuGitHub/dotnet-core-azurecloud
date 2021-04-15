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
        this.allowSearch = true;
        // ngOnChanges(changes: SimpleChanges){
        //   if (changes.toolBarList && (!changes.toolBarList.isFirstChange &&
        //     (changes.toolBarList.currentValue !==)
        // }
        this.onClick = (/**
         * @param {?} event
         * @return {?}
         */
        (event) => {
            this.onclick.emit(event);
        });
        this.onclick = new EventEmitter();
        this.searchClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        // this.buttonMapping = this.configService.configservice.ButtonIcon;
        // this.resources = this.configService.configservice.Resource;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onInput(event) {
        this.searchClick.emit(event.target.value);
    }
}
ToolbarComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-toolbar',
                template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"Search\" class=\"searchcontainer mr-1\" *ngIf=\"allowSearch\">\r\n    <input type=\"search\" autocomplete=\"off\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button\r\n      *ngIf=\"\r\n    configService.configservice.ButtonIcon[btn.rel.toLowerCase()] !== undefined &&\r\n    configService.configservice.ButtonIcon[btn.rel] !=='' && !btn.hidden\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"configService.configservice.Resource[btn.rel.toLowerCase()]\"\r\n      [iconname]=\"configService.configservice.ButtonIcon[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}@media only screen and (max-width:600px){#search-1 input[type=search]:focus{width:200px}}"]
            }] }
];
/** @nocollapse */
ToolbarComponent.ctorParameters = () => [
    { type: ConfigurationsetupService }
];
ToolbarComponent.propDecorators = {
    toolBarList: [{ type: Input }],
    allowSearch: [{ type: Input }],
    onclick: [{ type: Output }],
    searchClick: [{ type: Output }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3Rvb2xiYXIvdG9vbGJhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsSUFBSSxFQUFFLE1BQU0sV0FBVyxDQUFDO0FBQ2pDLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBUzlGLE1BQU0sT0FBTyxnQkFBZ0I7Ozs7SUFRM0IsWUFBbUIsYUFBd0M7UUFBeEMsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBTmxELGdCQUFXLEdBQUcsSUFBSSxDQUFDOzs7OztRQXFCNUIsWUFBTzs7OztRQUFHLENBQUMsS0FBYSxFQUFFLEVBQUU7WUFDMUIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDM0IsQ0FBQyxFQUFBO1FBaEJDLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUMxQyxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELFFBQVE7UUFDTixvRUFBb0U7UUFDcEUsOERBQThEO0lBQ2hFLENBQUM7Ozs7O0lBV00sT0FBTyxDQUFDLEtBQVU7UUFDdkIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUM1QyxDQUFDOzs7WUFsQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7Z0JBQzlCLGttQ0FBdUM7O2FBRXhDOzs7O1lBVlEseUJBQXlCOzs7MEJBWS9CLEtBQUs7MEJBQ0wsS0FBSztzQkFDTCxNQUFNOzBCQUNOLE1BQU07Ozs7SUFIUCx1Q0FBbUM7O0lBQ25DLHVDQUE0Qjs7SUFDNUIsbUNBQXdDOztJQUN4Qyx1Q0FBNEM7O0lBRTVDLHlDQUF5Qzs7SUFDekMscUNBQXFDOztJQWdCckMsbUNBRUM7O0lBakJXLHlDQUErQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCdXR0b24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdG9vbGJhcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3Rvb2xiYXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3Rvb2xiYXIuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVG9vbGJhckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgdG9vbEJhckxpc3Q6IExpc3Q8QnV0dG9uPjtcclxuICBASW5wdXQoKSBhbGxvd1NlYXJjaCA9IHRydWU7XHJcbiAgQE91dHB1dCgpIG9uY2xpY2s6IEV2ZW50RW1pdHRlcjxCdXR0b24+O1xyXG4gIEBPdXRwdXQoKSBzZWFyY2hDbGljazogRXZlbnRFbWl0dGVyPHN0cmluZz47XHJcblxyXG4gIGJ1dHRvbk1hcHBpbmc6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgcmVzb3VyY2VzOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyBjb25maWdTZXJ2aWNlOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLm9uY2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPEJ1dHRvbj4oKTtcclxuICAgIHRoaXMuc2VhcmNoQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgLy8gdGhpcy5idXR0b25NYXBwaW5nID0gdGhpcy5jb25maWdTZXJ2aWNlLmNvbmZpZ3NlcnZpY2UuQnV0dG9uSWNvbjtcclxuICAgIC8vIHRoaXMucmVzb3VyY2VzID0gdGhpcy5jb25maWdTZXJ2aWNlLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgfVxyXG5cclxuICAvLyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKXtcclxuICAvLyAgIGlmIChjaGFuZ2VzLnRvb2xCYXJMaXN0ICYmICghY2hhbmdlcy50b29sQmFyTGlzdC5pc0ZpcnN0Q2hhbmdlICYmXHJcbiAgLy8gICAgIChjaGFuZ2VzLnRvb2xCYXJMaXN0LmN1cnJlbnRWYWx1ZSAhPT0pXHJcbiAgLy8gfVxyXG5cclxuICBvbkNsaWNrID0gKGV2ZW50OiBCdXR0b24pID0+IHtcclxuICAgIHRoaXMub25jbGljay5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbklucHV0KGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuc2VhcmNoQ2xpY2suZW1pdChldmVudC50YXJnZXQudmFsdWUpO1xyXG4gIH1cclxufVxyXG4iXX0=