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
                    template: "<div class=\"cell-wrap-text\" *ngIf=\"params.colDef.field == 'entryNotes'\">\r\n    <div style=\"float:left;\">\r\n        <span [ngSwitch]=\"gridAPIRow.img\">\r\n          <span *ngSwitchCase=\"'IMG_USER'\"> <img src=\"assets/images/img_user.png\" title=\"Same user diary ,  not overdue\">\r\n          </span>\r\n        <span *ngSwitchCase=\"'IMG_USERS'\"> <img src=\"assets/images/img_users.png\" title=\"Other user diary ,  not overdue\">\r\n          </span>\r\n        <span *ngSwitchCase=\"'IMG_USERS_OVERDUE'\"> <img src=\"assets/images/user_task_overdue.png\" title=\"Other user diary , Overdue\">\r\n          </span>\r\n        <span *ngSwitchCase=\"'IMG_USER_OVERDUE'\"> <img src=\"./assets/images/img_user_overdue.png\" title=\"Same user diary ,  Overdue\">\r\n          </span>\r\n        <span *ngSwitchCase=\"'IMG_SYSTEM_OVERDUE'\"> <img src=\"assets/images/img_system_overdue.png\" title=\"System diary ,  overdue\">\r\n          </span>\r\n        <span *ngSwitchCase=\"'IMG_SYSTEM'\"> <img src=\"assets/images/img_system_overdue.png\" title=\"System diary ,  notoverdue\">\r\n          </span>\r\n        </span>\r\n        <span [ngSwitch]=\"gridAPIRow.grpflag\"> <span *ngSwitchCase=\"true\"> <img src=\"assets/images/diary-users.png\"\r\n                  title=\"Group\"> </span> <span *ngSwitchCase=\"false\"> <img src=\"assets/images/diary-user.png\" title=\"User\">\r\n          </span> </span>\r\n    </div>\r\n    <div [ngSwitch]=\"gridAPIRow.priority\">\r\n        <div *ngSwitchCase=\"'Important'\">\r\n            <div style=\"float: left;width: 23px;    background: #EC4242;border-radius: 19px;font-size: 15px;font-weight:bold;padding-left: 10px;padding-top: 1%;padding-right: 11px;\" class=\"cRadius\" class=\"bw35\">I</div>\r\n            <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n        </div>\r\n        <div *ngSwitchCase=\"'Required'\">\r\n            <div>\r\n                <div style=\"float: left;width: 23px;background: #BADA55;border-radius: 157px;font-size: 14px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">R</div>\r\n                <div style=\"     margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n            </div>\r\n        </div>\r\n        <div *ngSwitchCase=\"'Optional'\">\r\n            <div>\r\n                <div style=\"float: left;width: 23px;background: #73BBDC;border-radius: 19px;font-size: 16px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">O</div>\r\n                <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n            </div>\r\n        </div>\r\n    </div>\r\n</div>\r\n<div class=\"ui-grid-cell-contents\" *ngIf=\"params.colDef.field == 'tasksubject'\">\r\n    <a style=\"cursor:pointer\" title=\"{{gridAPIRow.tasksubject }}  {{gridAPIRow.entryNotes}} {{gridAPIRow.regarding}}\" (click)=\"invokeParentMethod();\">\r\n        <span class=\"ng-cell-headerName \"><b>Entry Id{{gridAPIRow.entry_id }} - {{gridAPIRow.tasksubject }}</b>\r\n      </span>\r\n    </a>\r\n    <br>\r\n    <span class=\"ng-cell-text txt1\">{{gridAPIRow.entryNotes}}</span><br> <span class=\"ng-cell-text txt1\">{{gridAPIRow.regarding}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'action'\">\r\n    <span><i class=\"mdi mdi-content-copy\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'errorLog' && gridAPIRow.errorLogList?.length\">\r\n    <span><i class=\"mdi mdi-alert-circle-outline\" style=\"color: #EC4242;\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'noteMemoCareTech'\">\r\n    <span><i class=\"materialdesign-icons mdi mdi-magnify\" style=\"border:none\" (click)=\"invokeParentMethod();\"></i> {{gridAPIRow.noteMemoCareTech}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'colorcode'\" class=\"ui-grid-cell-contents\">\r\n    <div style=\"float:left;\">\r\n        <span [ngSwitch]=\"gridAPIRow.colorCode\">\r\n          <span *ngSwitchCase=\"'5d9cec'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-blue\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'0a8a28'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-green\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'f05050'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-red\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'ff902b'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-orange\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'8929ef'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-purple\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'f5c962'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-yellow\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'A52A2A'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-brown\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'7266ba'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-voilet\"></i></span>\r\n        <span *ngSwitchCase=\"'6fd487'\">\r\n              <i class=\"materialdesign-icons mdi mdi-briefcase icon-lightgreen\"></i>\r\n          </span>\r\n        <span *ngSwitchCase=\"'fb59ee'\">\r\n              <i class=\"material-icons icon-pink\"></i>\r\n          </span>\r\n        </span>\r\n    </div>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'timestamp'\">\r\n    <span class=\"ng-cell-headerName \">{{gridAPIRow.timestampText }}\r\n  </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'isFavorite'\">\r\n    <div [ngSwitch]=\"gridAPIRow.isFavorite\">\r\n        <a *ngSwitchCase=\"true\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\" (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Unfavorite\">\r\n            <span class=\"material-icons\">star</span>\r\n        </a>\r\n        <a *ngSwitchCase=\"false\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\" (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Favorite\">\r\n            <span class=\"material-icons\">star_border</span>\r\n        </a>\r\n    </div>\r\n</div>",
                    styles: [".row-icon-padding-top7{padding-top:\"7px\"}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY2VsbHJlbmRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxNQUFNLGVBQWUsQ0FBQztBQUVsRDtJQUFBO0lBcUJBLENBQUM7Ozs7O0lBWkMsb0NBQU07Ozs7SUFBTixVQUFPLE1BQVc7UUFDZCxJQUFJLENBQUMsTUFBTSxHQUFHLE1BQU0sQ0FBQztRQUNyQixJQUFJLENBQUMsVUFBVSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUM7SUFDbEMsQ0FBQzs7OztJQUVNLGdEQUFrQjs7O0lBQXpCO1FBQ0ksSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsZUFBZSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLE1BQU0sRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsQ0FBQztJQUNyRyxDQUFDOzs7O0lBRUQscUNBQU87OztJQUFQO1FBQ0ksT0FBTyxLQUFLLENBQUM7SUFDakIsQ0FBQzs7Z0JBcEJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsZ0NBQWdDO29CQUMxQywreE1BQTBDOztpQkFFM0M7O0lBaUJELDBCQUFDO0NBQUEsQUFyQkQsSUFxQkM7U0FoQlksbUJBQW1COzs7SUFDOUIscUNBQW1COztJQUNuQix5Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWNlbGxyZW5kZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jZWxscmVuZGVyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jZWxscmVuZGVyLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIENlbGxyZW5kZXJDb21wb25lbnQge1xyXG4gIHB1YmxpYyBwYXJhbXM6IGFueTtcclxuICBwdWJsaWMgZ3JpZEFQSVJvdzogYW55O1xyXG5cclxuICBhZ0luaXQocGFyYW1zOiBhbnkpOiB2b2lkIHtcclxuICAgICAgdGhpcy5wYXJhbXMgPSBwYXJhbXM7XHJcbiAgICAgIHRoaXMuZ3JpZEFQSVJvdyA9IHBhcmFtcy5kYXRhO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGludm9rZVBhcmVudE1ldGhvZCgpIHtcclxuICAgICAgdGhpcy5wYXJhbXMuY29udGV4dC5jb21wb25lbnRQYXJlbnQuZ3JpZEV2ZW50Q2FsbCh0aGlzLnBhcmFtcy5jb2xEZWYsIHRoaXMucGFyYW1zLmRhdGEsICdjbGljaycpO1xyXG4gIH1cclxuXHJcbiAgcmVmcmVzaCgpOiBib29sZWFuIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gIH1cclxufVxyXG4iXX0=