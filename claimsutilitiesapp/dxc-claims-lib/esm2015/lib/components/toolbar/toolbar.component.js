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
        this.buttonMapping = this.configService.configservice.ButtonIcon;
        this.resources = this.configService.configservice.Resource;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onInput(event) {
        this.searchClick.emit(event.value);
    }
}
ToolbarComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-toolbar',
                template: "<div class=\"toolbarcontainer\">\r\n  <div id=\"search-1\" matTooltip=\"\" class=\"searchcontainer\">\r\n    <input type=\"search\" placeholder=\"Search\" (input)=\"onInput($event)\">\r\n  </div>\r\n  <ng-container *ngFor=\"let btn of toolBarList; index as i; first as isFirst; last as isLast;\">\r\n    <dxc-claims-button *ngIf=\"\r\n    buttonMapping[btn.rel.toLowerCase()] !== undefined && buttonMapping[btn.rel] !==''\"\r\n      [style.border-top-left-radius]=\"isFirst? '.40rem': '0rem'\"\r\n      [style.border-bottom-left-radius]=\"isFirst ? '.40rem': '0rem'\"\r\n      [style.border-top-right-radius]=\"isLast ? '.40rem': '0rem'\"\r\n      [style.border-bottom-right-radius]=\"isLast ? '.40rem': '0rem'\" [name]=\"btn.rel\"\r\n      [title]=\"resources[btn.rel.toLowerCase()]\" [iconname]=\"buttonMapping[btn.rel]\" (onclick)=\"onClick(btn)\">\r\n    </dxc-claims-button>\r\n  </ng-container>\r\n</div>\r\n",
                styles: [".toolbarcontainer{float:right;display:-webkit-box;display:flex;padding:.2em}.searchcontainer{border:1px solid rgba(34,36,38,.15);border-radius:.4rem;background:#fff;line-height:30px;min-width:0;min-width:17px;height:37px;flex-shrink:0}"]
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
    /**
     * @type {?}
     * @private
     */
    ToolbarComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9vbGJhci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3Rvb2xiYXIvdG9vbGJhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsSUFBSSxFQUFFLE1BQU0sV0FBVyxDQUFDO0FBQ2pDLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFTL0UsTUFBTSxPQUFPLGdCQUFnQjs7OztJQVEzQixZQUFvQixhQUF3QztRQUF4QyxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFObkQsZ0JBQVcsR0FBRyxJQUFJLENBQUM7UUFnQjVCLFlBQU87Ozs7UUFBRyxDQUFDLEtBQWEsRUFBRSxFQUFFO1lBQzFCLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzNCLENBQUMsRUFBQTtRQVhDLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUMxQyxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFDaEQsQ0FBQzs7OztJQUVELFFBQVE7UUFDTixJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLFVBQVUsQ0FBQztRQUNqRSxJQUFJLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQztJQUM3RCxDQUFDOzs7OztJQU1NLE9BQU8sQ0FBQyxLQUFVO1FBQ3ZCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNyQyxDQUFDOzs7WUE3QkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7Z0JBQzlCLDg1QkFBdUM7O2FBRXhDOzs7O1lBVlEseUJBQXlCOzs7MEJBWS9CLEtBQUs7MEJBQ0wsS0FBSztzQkFDTCxNQUFNOzBCQUNOLE1BQU07Ozs7SUFIUCx1Q0FBbUM7O0lBQ25DLHVDQUE0Qjs7SUFDNUIsbUNBQXdDOztJQUN4Qyx1Q0FBNEM7O0lBRTVDLHlDQUF5Qzs7SUFDekMscUNBQXFDOztJQVdyQyxtQ0FFQzs7Ozs7SUFaVyx5Q0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQnV0dG9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXRvb2xiYXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi90b29sYmFyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90b29sYmFyLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFRvb2xiYXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIHRvb2xCYXJMaXN0OiBMaXN0PEJ1dHRvbj47XHJcbiAgQElucHV0KCkgYWxsb3dTZWFyY2ggPSB0cnVlO1xyXG4gIEBPdXRwdXQoKSBvbmNsaWNrOiBFdmVudEVtaXR0ZXI8QnV0dG9uPjtcclxuICBAT3V0cHV0KCkgc2VhcmNoQ2xpY2s6IEV2ZW50RW1pdHRlcjxzdHJpbmc+O1xyXG5cclxuICBidXR0b25NYXBwaW5nOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHJlc291cmNlczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMub25jbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8QnV0dG9uPigpO1xyXG4gICAgdGhpcy5zZWFyY2hDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmJ1dHRvbk1hcHBpbmcgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5CdXR0b25JY29uO1xyXG4gICAgdGhpcy5yZXNvdXJjZXMgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoZXZlbnQ6IEJ1dHRvbikgPT4ge1xyXG4gICAgdGhpcy5vbmNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uSW5wdXQoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5zZWFyY2hDbGljay5lbWl0KGV2ZW50LnZhbHVlKTtcclxuICB9XHJcbn1cclxuIl19