/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/list/list.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ScrollService } from './../../services/scroll.service';
import { Component, Input, Output, EventEmitter } from '@angular/core';
var ListComponent = /** @class */ (function () {
    function ListComponent(scrollService) {
        var _this = this;
        this.scrollService = scrollService;
        this.sortOrder = 'asc';
        this.sortField = 'title';
        this.hrefContent = '';
        this.modeState = {};
        this.currentselectionChange = new EventEmitter();
        this.selectEvent = new EventEmitter();
        this.selected = (/**
         * @param {?} item
         * @return {?}
         */
        function (item) {
            _this.currentselection = item;
            _this.currentselectionChange.emit(item);
            _this.selectEvent.emit(item);
            if (item.name) {
                _this.scrollToId(item.name);
            }
        });
    }
    /**
     * @return {?}
     */
    ListComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    ListComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
    };
    /**
     * @param {?} id
     * @return {?}
     */
    ListComponent.prototype.scrollToId = /**
     * @param {?} id
     * @return {?}
     */
    function (id) {
        this.scrollService.scrollToElementById('scroll_' + id);
    };
    /**
     * @param {?} element
     * @return {?}
     */
    ListComponent.prototype.scrollToElement = /**
     * @param {?} element
     * @return {?}
     */
    function (element) {
        this.scrollService.scrollToElement(element);
    };
    ListComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-list',
                    template: "<div class=\"card-body list-card h-100 p-1\">\r\n  <ul class=\"list-unstyled mb-0\" role=\"tablist\">\r\n    <ng-container *ngFor=\"let item of list  | sortBy: sortOrder: sortField\">\r\n      <li id=\"{{item?.name || item?.id}}\" role=\"tab\" [attr.aria-label]=\"item?.title || item?.label\" class=\"leftMenuItem\"\r\n      [class.highlightsection]=\"currentselection?.name === item?.name\"\r\n      (click)=\"selected(item)\">\r\n      <mat-icon *ngIf=\"item?.iconname !== '' || item?.iconName !== ''\" class=\"material-icons left-material-icons-fdm\">{{item?.iconname || item?.iconName}}</mat-icon>\r\n      <a  href=\"javascript:void(0);\" target=\"_self\" class=\"btn-link-list\"\r\n        [class.highlightext]=\"currentselection?.name === item?.name\">{{item?.title || item?.label}}</a>\r\n    </li>\r\n    </ng-container>\r\n  </ul>\r\n</div>\r\n",
                    styles: [".leftMenuItem{cursor:pointer;padding:5px 0 5px 5px;position:relative;border:1px solid #f3f3f3;margin-bottom:0}.highlightsection{font-size:13px;border-left:3px solid #499fea;padding:4px 6px;margin-bottom:10px}.highlightext{color:#499fea!important}.list-card{padding:.2em;height:84vh}"]
                }] }
    ];
    /** @nocollapse */
    ListComponent.ctorParameters = function () { return [
        { type: ScrollService }
    ]; };
    ListComponent.propDecorators = {
        list: [{ type: Input }],
        sortOrder: [{ type: Input, args: ['sortorder',] }],
        sortField: [{ type: Input, args: ['sortfield',] }],
        hrefContent: [{ type: Input, args: ['hrefcontent',] }],
        modeState: [{ type: Input }],
        currentselectionChange: [{ type: Output }],
        selectEvent: [{ type: Output }],
        currentselection: [{ type: Input }]
    };
    return ListComponent;
}());
export { ListComponent };
if (false) {
    /** @type {?} */
    ListComponent.prototype.list;
    /** @type {?} */
    ListComponent.prototype.sortOrder;
    /** @type {?} */
    ListComponent.prototype.sortField;
    /** @type {?} */
    ListComponent.prototype.hrefContent;
    /** @type {?} */
    ListComponent.prototype.modeState;
    /** @type {?} */
    ListComponent.prototype.currentselectionChange;
    /** @type {?} */
    ListComponent.prototype.selectEvent;
    /** @type {?} */
    ListComponent.prototype.currentselection;
    /** @type {?} */
    ListComponent.prototype.selected;
    /**
     * @type {?}
     * @private
     */
    ListComponent.prototype.scrollService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGlzdC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xpc3QvbGlzdC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDaEUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBNEIsTUFBTSxlQUFlLENBQUM7QUFFekc7SUFjRSx1QkFBb0IsYUFBNEI7UUFBaEQsaUJBQXFEO1FBQWpDLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBUDVCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFDbEIsY0FBUyxHQUFHLE9BQU8sQ0FBQztRQUNsQixnQkFBVyxHQUFHLEVBQUUsQ0FBQztRQUM5QixjQUFTLEdBQUcsRUFBRSxDQUFDO1FBQ2QsMkJBQXNCLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNqRCxnQkFBVyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBU25FLGFBQVE7Ozs7UUFBRyxVQUFDLElBQUk7WUFDZCxLQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDO1lBQzdCLEtBQUksQ0FBQyxzQkFBc0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDdkMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDNUIsSUFBSSxJQUFJLENBQUMsSUFBSSxFQUFFO2dCQUNiLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO2FBQzVCO1FBQ0gsQ0FBQyxFQUFBO0lBZG1ELENBQUM7Ozs7SUFFckQsZ0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Ozs7SUFFRCxtQ0FBVzs7OztJQUFYLFVBQVksT0FBc0I7SUFDbEMsQ0FBQzs7Ozs7SUFTRCxrQ0FBVTs7OztJQUFWLFVBQVcsRUFBVTtRQUNuQixJQUFJLENBQUMsYUFBYSxDQUFDLG1CQUFtQixDQUFDLFNBQVMsR0FBQyxFQUFFLENBQUMsQ0FBQztJQUN2RCxDQUFDOzs7OztJQUVELHVDQUFlOzs7O0lBQWYsVUFBZ0IsT0FBb0I7UUFDbEMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxlQUFlLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDOUMsQ0FBQzs7Z0JBbkNGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsaUJBQWlCO29CQUMzQixrMkJBQW9DOztpQkFFckM7Ozs7Z0JBUFEsYUFBYTs7O3VCQVNuQixLQUFLOzRCQUNMLEtBQUssU0FBQyxXQUFXOzRCQUNqQixLQUFLLFNBQUMsV0FBVzs4QkFDakIsS0FBSyxTQUFDLGFBQWE7NEJBQ25CLEtBQUs7eUNBQ0wsTUFBTTs4QkFDTixNQUFNO21DQUNOLEtBQUs7O0lBdUJSLG9CQUFDO0NBQUEsQUFwQ0QsSUFvQ0M7U0EvQlksYUFBYTs7O0lBQ3hCLDZCQUFtQjs7SUFDbkIsa0NBQXNDOztJQUN0QyxrQ0FBd0M7O0lBQ3hDLG9DQUF1Qzs7SUFDdkMsa0NBQXdCOztJQUN4QiwrQ0FBMkQ7O0lBQzNELG9DQUFtRTs7SUFDbkUseUNBQStCOztJQVEvQixpQ0FPQzs7Ozs7SUFkVyxzQ0FBb0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTY3JvbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zY3JvbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWxpc3QnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9saXN0LmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9saXN0LmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIExpc3RDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGxpc3Q6IGFueTtcclxuICBASW5wdXQoJ3NvcnRvcmRlcicpIHNvcnRPcmRlciA9ICdhc2MnO1xyXG4gIEBJbnB1dCgnc29ydGZpZWxkJykgc29ydEZpZWxkID0gJ3RpdGxlJztcclxuICBASW5wdXQoJ2hyZWZjb250ZW50JykgaHJlZkNvbnRlbnQgPSAnJztcclxuICBASW5wdXQoKSBtb2RlU3RhdGUgPSB7fTtcclxuICBAT3V0cHV0KCkgY3VycmVudHNlbGVjdGlvbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzZWxlY3RFdmVudDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBASW5wdXQoKSBjdXJyZW50c2VsZWN0aW9uOiBhbnk7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBzY3JvbGxTZXJ2aWNlOiBTY3JvbGxTZXJ2aWNlKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgfVxyXG4gIHNlbGVjdGVkID0gKGl0ZW0pID0+IHtcclxuICAgIHRoaXMuY3VycmVudHNlbGVjdGlvbiA9IGl0ZW07XHJcbiAgICB0aGlzLmN1cnJlbnRzZWxlY3Rpb25DaGFuZ2UuZW1pdChpdGVtKTtcclxuICAgIHRoaXMuc2VsZWN0RXZlbnQuZW1pdChpdGVtKTtcclxuICAgIGlmIChpdGVtLm5hbWUpIHtcclxuICAgICAgdGhpcy5zY3JvbGxUb0lkKGl0ZW0ubmFtZSk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIHNjcm9sbFRvSWQoaWQ6IHN0cmluZykge1xyXG4gICAgdGhpcy5zY3JvbGxTZXJ2aWNlLnNjcm9sbFRvRWxlbWVudEJ5SWQoJ3Njcm9sbF8nK2lkKTtcclxuICB9XHJcblxyXG4gIHNjcm9sbFRvRWxlbWVudChlbGVtZW50OiBIVE1MRWxlbWVudCkge1xyXG4gICAgdGhpcy5zY3JvbGxTZXJ2aWNlLnNjcm9sbFRvRWxlbWVudChlbGVtZW50KTtcclxuICB9XHJcbn1cclxuIl19