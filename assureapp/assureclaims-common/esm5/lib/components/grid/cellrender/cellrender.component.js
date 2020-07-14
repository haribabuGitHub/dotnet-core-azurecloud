/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/cellrender/cellrender.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component } from '@angular/core';
var CellrenderComponent = /** @class */ (function () {
    function CellrenderComponent() {
    }
    /**
     * @param {?} params
     * @return {?}
     */
    CellrenderComponent.prototype.agInit = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        this.params = params;
        this.gridAPIRow = params.data;
    };
    /**
     * @return {?}
     */
    CellrenderComponent.prototype.invokeParentMethod = /**
     * @return {?}
     */
    function () {
        this.params.context.componentParent.gridEventCall(this.params.colDef, this.params.data, 'click');
    };
    /**
     * @return {?}
     */
    CellrenderComponent.prototype.refresh = /**
     * @return {?}
     */
    function () {
        return false;
    };
    CellrenderComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-cellrender',
                    template: "<div class=\"cell-wrap-text\" *ngIf=\"params.colDef.field == 'entryNotes'\">\n  <div style=\"float:left;\">\n      <span [ngSwitch]=\"gridAPIRow.img\">\n          <span *ngSwitchCase=\"'IMG_USER'\"> <img src=\"assets/images/img_user.png\" title=\"Same user diary ,  not overdue\">\n          </span>\n          <span *ngSwitchCase=\"'IMG_USERS'\"> <img src=\"assets/images/img_users.png\" title=\"Other user diary ,  not overdue\">\n          </span>\n          <span *ngSwitchCase=\"'IMG_USERS_OVERDUE'\"> <img src=\"assets/images/user_task_overdue.png\" title=\"Other user diary , Overdue\">\n          </span>\n          <span *ngSwitchCase=\"'IMG_USER_OVERDUE'\"> <img src=\"./assets/images/img_user_overdue.png\" title=\"Same user diary ,  Overdue\">\n          </span>\n          <span *ngSwitchCase=\"'IMG_SYSTEM_OVERDUE'\"> <img src=\"assets/images/img_system_overdue.png\" title=\"System diary ,  overdue\">\n          </span>\n          <span *ngSwitchCase=\"'IMG_SYSTEM'\"> <img src=\"assets/images/img_system_overdue.png\" title=\"System diary ,  notoverdue\">\n          </span>\n      </span>\n      <span [ngSwitch]=\"gridAPIRow.grpflag\"> <span *ngSwitchCase=\"true\"> <img src=\"assets/images/diary-users.png\"\n                  title=\"Group\"> </span> <span *ngSwitchCase=\"false\"> <img src=\"assets/images/diary-user.png\" title=\"User\">\n          </span> </span>\n  </div>\n  <div [ngSwitch]=\"gridAPIRow.priority\">\n      <div *ngSwitchCase=\"'Important'\">\n          <div style=\"float: left;width: 23px;    background: #EC4242;border-radius: 19px;font-size: 15px;font-weight:bold;padding-left: 10px;padding-top: 1%;padding-right: 11px;\"\n              class=\"cRadius\" class=\"bw35\">I</div>\n          <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\n      </div>\n      <div *ngSwitchCase=\"'Required'\">\n          <div>\n              <div style=\"float: left;width: 23px;background: #BADA55;border-radius: 157px;font-size: 14px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">R</div>\n              <div style=\"     margin-left: 26px;\">{{gridAPIRow.priority }}</div>\n          </div>\n      </div>\n      <div *ngSwitchCase=\"'Optional'\">\n          <div>\n              <div style=\"float: left;width: 23px;background: #73BBDC;border-radius: 19px;font-size: 16px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">O</div>\n              <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\n          </div>\n      </div>\n  </div>\n</div>\n<div class=\"ui-grid-cell-contents\" *ngIf=\"params.colDef.field == 'tasksubject'\">\n  <a style=\"cursor:pointer\" title=\"{{gridAPIRow.tasksubject }}  {{gridAPIRow.entryNotes}} {{gridAPIRow.regarding}}\"\n      (click)=\"invokeParentMethod();\">\n      <span class=\"ng-cell-headerName \"><b>Entry Id{{gridAPIRow.entry_id }} - {{gridAPIRow.tasksubject }}</b>\n      </span>\n  </a>\n  <br>\n  <span class=\"ng-cell-text txt1\">{{gridAPIRow.entryNotes}}</span><br> <span class=\"ng-cell-text txt1\">{{gridAPIRow.regarding}}</span>\n</div>\n<div *ngIf=\"params.colDef.field == 'action'\">\n  <span><i class=\"mdi mdi-content-copy\" (click)=\"invokeParentMethod();\"></i> </span>\n</div>\n\n<div *ngIf=\"params.colDef.field == 'errorLog' && gridAPIRow.errorLogList?.length\">\n<span><i class=\"mdi mdi-alert-circle-outline\" style=\"color: #EC4242;\" (click)=\"invokeParentMethod();\"></i> </span>\n</div>\n\n<div *ngIf=\"params.colDef.field == 'noteMemoCareTech'\">\n      <span><i class=\"materialdesign-icons mdi mdi-magnify\" style=\"border:none\" (click)=\"invokeParentMethod();\"></i> {{gridAPIRow.noteMemoCareTech}}</span>\n  </div>\n<div *ngIf=\"params.colDef.field == 'colorcode'\" class=\"ui-grid-cell-contents\">\n  <div style=\"float:left;\">\n      <span [ngSwitch]=\"gridAPIRow.colorCode\">\n          <span *ngSwitchCase=\"'5d9cec'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-blue\"></i>\n          </span>\n          <span *ngSwitchCase=\"'0a8a28'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-green\"></i>\n          </span>\n          <span *ngSwitchCase=\"'f05050'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-red\"></i>\n          </span>\n          <span *ngSwitchCase=\"'ff902b'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-orange\"></i>\n          </span>\n          <span *ngSwitchCase=\"'8929ef'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-purple\"></i>\n          </span>\n          <span *ngSwitchCase=\"'f5c962'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-yellow\"></i>\n          </span>\n          <span *ngSwitchCase=\"'A52A2A'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-brown\"></i>\n          </span>\n          <span *ngSwitchCase=\"'7266ba'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-voilet\"></i></span>\n          <span *ngSwitchCase=\"'6fd487'\">\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-lightgreen\"></i>\n          </span>\n          <span *ngSwitchCase=\"'fb59ee'\">\n              <i class=\"material-icons icon-pink\"></i>\n          </span>\n      </span>\n  </div>\n</div>\n<div *ngIf=\"params.colDef.field == 'timestamp'\">\n  <span class=\"ng-cell-headerName \">{{gridAPIRow.timestampText }}\n  </span>\n</div>\n",
                    styles: [""]
                }] }
    ];
    return CellrenderComponent;
}());
export { CellrenderComponent };
if (false) {
    /** @type {?} */
    CellrenderComponent.prototype.params;
    /** @type {?} */
    CellrenderComponent.prototype.gridAPIRow;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY2VsbHJlbmRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxNQUFNLGVBQWUsQ0FBQztBQUVsRDtJQUFBO0lBcUJBLENBQUM7Ozs7O0lBWkMsb0NBQU07Ozs7SUFBTixVQUFPLE1BQVc7UUFDZCxJQUFJLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztRQUNyQixJQUFJLENBQUMsVUFBVSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUM7SUFDbEMsQ0FBQzs7OztJQUVNLGdEQUFrQjs7O0lBQXpCO1FBQ0ksSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsZUFBZSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLE1BQU0sRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsQ0FBQztJQUNyRyxDQUFDOzs7O0lBRUQscUNBQU87OztJQUFQO1FBQ0ksT0FBTyxLQUFLLENBQUM7SUFDakIsQ0FBQzs7Z0JBcEJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsZ0NBQWdDO29CQUMxQyxzM0tBQTBDOztpQkFFM0M7O0lBaUJELDBCQUFDO0NBQUEsQUFyQkQsSUFxQkM7U0FoQlksbUJBQW1COzs7SUFDOUIscUNBQW1COztJQUNuQix5Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuXG5AQ29tcG9uZW50KHtcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWNlbGxyZW5kZXInLFxuICB0ZW1wbGF0ZVVybDogJy4vY2VsbHJlbmRlci5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL2NlbGxyZW5kZXIuY29tcG9uZW50LnNjc3MnXVxufSlcbmV4cG9ydCBjbGFzcyBDZWxscmVuZGVyQ29tcG9uZW50IHtcbiAgcHVibGljIHBhcmFtczogYW55O1xuICBwdWJsaWMgZ3JpZEFQSVJvdzogYW55O1xuXG4gIGFnSW5pdChwYXJhbXM6IGFueSk6IHZvaWQge1xuICAgICAgdGhpcy5wYXJhbXMgPSBwYXJhbXM7XG4gICAgICB0aGlzLmdyaWRBUElSb3cgPSBwYXJhbXMuZGF0YTtcbiAgfVxuXG4gIHB1YmxpYyBpbnZva2VQYXJlbnRNZXRob2QoKSB7XG4gICAgICB0aGlzLnBhcmFtcy5jb250ZXh0LmNvbXBvbmVudFBhcmVudC5ncmlkRXZlbnRDYWxsKHRoaXMucGFyYW1zLmNvbERlZiwgdGhpcy5wYXJhbXMuZGF0YSwgJ2NsaWNrJyk7XG4gIH1cblxuICByZWZyZXNoKCk6IGJvb2xlYW4ge1xuICAgICAgcmV0dXJuIGZhbHNlO1xuICB9XG59XG4iXX0=