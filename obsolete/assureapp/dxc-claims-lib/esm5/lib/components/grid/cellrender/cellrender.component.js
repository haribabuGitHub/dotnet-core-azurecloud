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
                    selector: 'dxc-claims-cellrender',
                    template: "<div class=\"cell-wrap-text\" *ngIf=\"params.colDef.field == 'entryNotes'\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.img\">\r\n      <span *ngSwitchCase=\"'IMG_USER'\"> <img src=\"assets/images/img_user.png\" title=\"Same user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS'\"> <img src=\"assets/images/img_users.png\" title=\"Other user diary ,  not overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USERS_OVERDUE'\"> <img src=\"assets/images/user_task_overdue.png\"\r\n          title=\"Other user diary , Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_USER_OVERDUE'\"> <img src=\"./assets/images/img_user_overdue.png\"\r\n          title=\"Same user diary ,  Overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM_OVERDUE'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  overdue\">\r\n      </span>\r\n      <span *ngSwitchCase=\"'IMG_SYSTEM'\"> <img src=\"assets/images/img_system_overdue.png\"\r\n          title=\"System diary ,  notoverdue\">\r\n      </span>\r\n    </span>\r\n    <span [ngSwitch]=\"gridAPIRow.grpflag\"> <span *ngSwitchCase=\"true\"> <img src=\"assets/images/diary-users.png\"\r\n          title=\"Group\"> </span> <span *ngSwitchCase=\"false\"> <img src=\"assets/images/diary-user.png\" title=\"User\">\r\n      </span> </span>\r\n  </div>\r\n  <div [ngSwitch]=\"gridAPIRow.priority\">\r\n    <div *ngSwitchCase=\"'Important'\">\r\n      <div\r\n        style=\"float: left;width: 23px;    background: #EC4242;border-radius: 19px;font-size: 15px;font-weight:bold;padding-left: 10px;padding-top: 1%;padding-right: 11px;\"\r\n        class=\"cRadius\" class=\"bw35\">I</div>\r\n      <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Required'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #BADA55;border-radius: 157px;font-size: 14px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          R</div>\r\n        <div style=\"     margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n    <div *ngSwitchCase=\"'Optional'\">\r\n      <div>\r\n        <div\r\n          style=\"float: left;width: 23px;background: #73BBDC;border-radius: 19px;font-size: 16px;font-weight:bold;padding-left: 6px; padding-top: 1%;padding-right: 11px;\">\r\n          O</div>\r\n        <div style=\" margin-left: 26px;\">{{gridAPIRow.priority }}</div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n<div class=\"ui-grid-cell-contents\" *ngIf=\"params.colDef.field == 'tasksubject'\">\r\n  <a style=\"cursor:pointer\" title=\"{{gridAPIRow.tasksubject }}  {{gridAPIRow.entryNotes}} {{gridAPIRow.regarding}}\"\r\n    (click)=\"invokeParentMethod();\">\r\n    <span class=\"ng-cell-headerName \"><b>Entry Id{{gridAPIRow.entry_id }} - {{gridAPIRow.tasksubject }}</b>\r\n    </span>\r\n  </a>\r\n  <br>\r\n  <span class=\"ng-cell-text txt1\">{{gridAPIRow.entryNotes}}</span><br> <span\r\n    class=\"ng-cell-text txt1\">{{gridAPIRow.regarding}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'action'\">\r\n  <span><i class=\"mdi mdi-content-copy\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'errorLog' && gridAPIRow.errorLogList?.length\">\r\n  <span><i class=\"mdi mdi-alert-circle-outline\" style=\"color: #EC4242;\" (click)=\"invokeParentMethod();\"></i> </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'noteMemoCareTech'\">\r\n  <span><i class=\"materialdesign-icons mdi mdi-magnify\" style=\"border:none\" (click)=\"invokeParentMethod();\"></i>\r\n    {{gridAPIRow.noteMemoCareTech}}</span>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'colorcode'\" class=\"ui-grid-cell-contents\">\r\n  <div style=\"float:left;\">\r\n    <span [ngSwitch]=\"gridAPIRow.colorCode\">\r\n      <span *ngSwitchCase=\"'5d9cec'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-blue\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'0a8a28'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-green\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f05050'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-red\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'ff902b'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-orange\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'8929ef'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-purple\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'f5c962'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-yellow\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'A52A2A'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-brown\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'7266ba'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-voilet\"></i></span>\r\n      <span *ngSwitchCase=\"'6fd487'\">\r\n        <i class=\"materialdesign-icons mdi mdi-briefcase icon-lightgreen\"></i>\r\n      </span>\r\n      <span *ngSwitchCase=\"'fb59ee'\">\r\n        <i class=\"material-icons icon-pink\"></i>\r\n      </span>\r\n    </span>\r\n  </div>\r\n</div>\r\n<div *ngIf=\"params.colDef.field == 'timestamp'\">\r\n  <span class=\"ng-cell-headerName \">{{gridAPIRow.timestampText }}\r\n  </span>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'isFavorite'\">\r\n  <div [ngSwitch]=\"gridAPIRow.isFavorite\">\r\n    <a *ngSwitchCase=\"true\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Unfavorite\">\r\n      <span class=\"material-icons\">star</span>\r\n    </a>\r\n    <a *ngSwitchCase=\"false\" class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\"\r\n      (click)=\"gridAPIRow.isFavorite = !gridAPIRow.isFavorite; invokeParentMethod();\" title=\"Mark Favorite\">\r\n      <span class=\"material-icons\">star_border</span>\r\n    </a>\r\n  </div>\r\n</div>\r\n\r\n<div *ngIf=\"params.colDef.field == 'history'\">\r\n  <a class=\"row-icon-padding-top7\" href=\"javascript:void(0)\" tabindex=\"0\" (click)=\"invokeParentMethod();\"\r\n    title=\"History\">\r\n    <span class=\"material-icons\">history_edu</span>\r\n  </a>\r\n</div>\r\n\r\n\r\n<div *ngIf=\"params.colDef.field == 'proressstatus'\" class=\"progress bg-light\" style=\"width: 100px; border-bottom: none !important; height: 20px;\">\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 0 || gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 1 || gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-success progress-bar-striped progress-bar-animated\" style=\"width:33.3%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 2\" class=\"progress-bar bg-warning progress-bar-striped progress-bar-animated\" style=\"width:33.4%\"></div>\r\n  <div *ngIf=\"gridAPIRow.isFavorite == 3\" class=\"progress-bar bg-dark progress-bar-striped progress-bar-animated\" style=\"width:100%\">Rejected</div>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY2VsbHJlbmRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsTUFBTSxlQUFlLENBQUM7QUFFbEQ7SUFBQTtJQXFCQSxDQUFDOzs7OztJQVpDLG9DQUFNOzs7O0lBQU4sVUFBTyxNQUFXO1FBQ2QsSUFBSSxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7UUFDckIsSUFBSSxDQUFDLFVBQVUsR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDO0lBQ2xDLENBQUM7Ozs7SUFFTSxnREFBa0I7OztJQUF6QjtRQUNJLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLGVBQWUsQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxNQUFNLEVBQUUsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLENBQUM7SUFDckcsQ0FBQzs7OztJQUVELHFDQUFPOzs7SUFBUDtRQUNJLE9BQU8sS0FBSyxDQUFDO0lBQ2pCLENBQUM7O2dCQXBCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHVCQUF1QjtvQkFDakMseXVPQUEwQzs7aUJBRTNDOztJQWlCRCwwQkFBQztDQUFBLEFBckJELElBcUJDO1NBaEJZLG1CQUFtQjs7O0lBQzlCLHFDQUFtQjs7SUFDbkIseUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1jZWxscmVuZGVyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY2VsbHJlbmRlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY2VsbHJlbmRlci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDZWxscmVuZGVyQ29tcG9uZW50IHtcclxuICBwdWJsaWMgcGFyYW1zOiBhbnk7XHJcbiAgcHVibGljIGdyaWRBUElSb3c6IGFueTtcclxuXHJcbiAgYWdJbml0KHBhcmFtczogYW55KTogdm9pZCB7XHJcbiAgICAgIHRoaXMucGFyYW1zID0gcGFyYW1zO1xyXG4gICAgICB0aGlzLmdyaWRBUElSb3cgPSBwYXJhbXMuZGF0YTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBpbnZva2VQYXJlbnRNZXRob2QoKSB7XHJcbiAgICAgIHRoaXMucGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwodGhpcy5wYXJhbXMuY29sRGVmLCB0aGlzLnBhcmFtcy5kYXRhLCAnY2xpY2snKTtcclxuICB9XHJcblxyXG4gIHJlZnJlc2goKTogYm9vbGVhbiB7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICB9XHJcbn1cclxuIl19