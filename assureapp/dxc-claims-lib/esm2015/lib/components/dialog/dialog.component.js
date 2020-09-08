/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
export class DialogComponent {
    constructor() {
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    startKeyPress($event) {
        if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
            if (this.returntoend.nativeElement.focus) {
                this.returntoend.nativeElement.tabindex = "0";
                this.returntoend.nativeElement.focus();
            }
        }
        else if ($event.keyCode == 27) {
            this.onCloseClick.emit($event);
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    endFocus($event) {
        if (this.dialogstart.nativeElement.focus)
            this.dialogstart.nativeElement.focus();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    returnFocusOut($event) {
        this.returntoend.nativeElement.tabindex = "-1";
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onCloseHandler($event) {
        this.onCloseClick.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onBackgroundClickHandler($event) {
        this.onBackgroundClick.emit($event);
    }
}
DialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-dialog',
                template: "<dxc-dialog [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"isCloseVisible\"\r\n  (onCloseClick)=\"onCloseHandler($event)\" (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <div #dialogstart (keydown)=\"startKeyPress($event)\" tabindex=\"0\" role=\"dialog\" attr.aria-labelledby=\"{{arialabelledby}}\" attr.aria-describedby=\"{{ariadescribedby}}\"\r\n    attr.aria-modal='true' autofocus=\"true\">\r\n    <ng-content></ng-content>\r\n    <span #returntoend tabindex=\"-1\" (onblur)=\"returnFocusOut($event)\"></span>\r\n    <span #dialogend tabindex=\"0\" (focus)=\"endFocus($event)\"></span>\r\n  </div>\r\n</dxc-dialog>\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
DialogComponent.ctorParameters = () => [];
DialogComponent.propDecorators = {
    overlay: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    padding: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    ariadescribedby: [{ type: Input }],
    onCloseClick: [{ type: Output }],
    onBackgroundClick: [{ type: Output }],
    dialogstart: [{ type: ViewChild, args: ['dialogstart', { read: ElementRef, static: false },] }],
    returntoend: [{ type: ViewChild, args: ['returntoend', { read: ElementRef, static: false },] }],
    dialogend: [{ type: ViewChild, args: ['dialogend', { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    DialogComponent.prototype.overlay;
    /** @type {?} */
    DialogComponent.prototype.isCloseVisible;
    /** @type {?} */
    DialogComponent.prototype.padding;
    /** @type {?} */
    DialogComponent.prototype.arialabelledby;
    /** @type {?} */
    DialogComponent.prototype.ariadescribedby;
    /** @type {?} */
    DialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DialogComponent.prototype.onBackgroundClick;
    /** @type {?} */
    DialogComponent.prototype.dialogstart;
    /** @type {?} */
    DialogComponent.prototype.returntoend;
    /** @type {?} */
    DialogComponent.prototype.dialogend;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZGlhbG9nL2RpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQVksTUFBTSxlQUFlLENBQUM7QUFPaEgsTUFBTSxPQUFPLGVBQWU7SUFZMUI7UUFOVSxpQkFBWSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdkMsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQUt0QyxDQUFDOzs7O0lBRWpCLFFBQVE7SUFDUixDQUFDOzs7OztJQUVELGFBQWEsQ0FBQyxNQUFXO1FBQ3ZCLElBQUksTUFBTSxDQUFDLFFBQVEsSUFBSSxNQUFNLENBQUMsT0FBTyxJQUFJLENBQUMsSUFBSSxNQUFNLENBQUMsVUFBVSxJQUFJLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxFQUFFO1lBQ2pHLElBQUksSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFO2dCQUN4QyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxRQUFRLEdBQUcsR0FBRyxDQUFDO2dCQUM5QyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLEVBQUUsQ0FBQzthQUN4QztTQUNGO2FBQ0ksSUFBRyxNQUFNLENBQUMsT0FBTyxJQUFJLEVBQUUsRUFBQztZQUMzQixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztTQUNoQztJQUNILENBQUM7Ozs7O0lBRUQsUUFBUSxDQUFDLE1BQVc7UUFDbEIsSUFBSSxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLO1lBQ3RDLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLEtBQUssRUFBRSxDQUFDO0lBQzNDLENBQUM7Ozs7O0lBRUQsY0FBYyxDQUFDLE1BQVc7UUFDeEIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQztJQUNqRCxDQUFDOzs7OztJQUVNLGNBQWMsQ0FBQyxNQUFXO1FBQy9CLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pDLENBQUM7Ozs7O0lBRU0sd0JBQXdCLENBQUMsTUFBVztRQUN6QyxJQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ3RDLENBQUM7OztZQWpERixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtnQkFDN0IsMHBCQUFzQzs7YUFFdkM7Ozs7O3NCQUVFLEtBQUs7NkJBQ0wsS0FBSztzQkFDTCxLQUFLOzZCQUNMLEtBQUs7OEJBQ0wsS0FBSzsyQkFDTCxNQUFNO2dDQUNOLE1BQU07MEJBQ04sU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTswQkFDNUQsU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt3QkFDNUQsU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQVQzRCxrQ0FBMEI7O0lBQzFCLHlDQUFpQzs7SUFDakMsa0NBQXNCOztJQUN0Qix5Q0FBZ0M7O0lBQ2hDLDBDQUFpQzs7SUFDakMsdUNBQWlEOztJQUNqRCw0Q0FBc0Q7O0lBQ3RELHNDQUF1Rjs7SUFDdkYsc0NBQXVGOztJQUN2RixvQ0FBbUYiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIFByb3ZpZGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGlhbG9nJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZGlhbG9nLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9kaWFsb2cuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRGlhbG9nQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBvdmVybGF5OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFyaWFkZXNjcmliZWRieTogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBvbkNsb3NlQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgb25CYWNrZ3JvdW5kQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAVmlld0NoaWxkKCdkaWFsb2dzdGFydCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBkaWFsb2dzdGFydDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdyZXR1cm50b2VuZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSByZXR1cm50b2VuZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdkaWFsb2dlbmQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZGlhbG9nZW5kOiBFbGVtZW50UmVmO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIHN0YXJ0S2V5UHJlc3MoJGV2ZW50OiBhbnkpIHtcclxuICAgIGlmICgkZXZlbnQuc2hpZnRLZXkgJiYgJGV2ZW50LmtleUNvZGUgPT0gOSAmJiAkZXZlbnQuc3JjRWxlbWVudCA9PSB0aGlzLmRpYWxvZ3N0YXJ0Lm5hdGl2ZUVsZW1lbnQpIHtcclxuICAgICAgaWYgKHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC5mb2N1cykge1xyXG4gICAgICAgIHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC50YWJpbmRleCA9IFwiMFwiO1xyXG4gICAgICAgIHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC5mb2N1cygpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmKCRldmVudC5rZXlDb2RlID09IDI3KXtcclxuICAgICAgdGhpcy5vbkNsb3NlQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZW5kRm9jdXMoJGV2ZW50OiBhbnkpIHtcclxuICAgIGlmICh0aGlzLmRpYWxvZ3N0YXJ0Lm5hdGl2ZUVsZW1lbnQuZm9jdXMpXHJcbiAgICAgIHRoaXMuZGlhbG9nc3RhcnQubmF0aXZlRWxlbWVudC5mb2N1cygpO1xyXG4gIH1cclxuXHJcbiAgcmV0dXJuRm9jdXNPdXQoJGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC50YWJpbmRleCA9IFwiLTFcIjtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQmFja2dyb3VuZENsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkJhY2tncm91bmRDbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==