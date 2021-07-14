import { Component, Input } from '@angular/core';
export class DxcPageErrorsComponent {
    constructor() {
        this.listOfErrors = () => {
            return Object.keys(this.control.errors)
                .map(field => this.getMessage());
        };
    }
    shouldShowErrors() {
        return this.control &&
            this.control.errors &&
            (this.control.dirty || this.control.touched);
    }
    getMessage() {
        if (this.errormessages['validate' + this.fieldname]) {
            return this.errormessages['validate' + this.fieldname];
        }
        else {
            return this.gridGlobalRequiredValidation;
        }
    }
}
DxcPageErrorsComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-show-errors',
                template: `
   <ul *ngIf="shouldShowErrors()">
     <li style="color: red" *ngFor="let error of listOfErrors()">{{error}}</li>
   </ul>
 `
            },] }
];
DxcPageErrorsComponent.propDecorators = {
    control: [{ type: Input }],
    fieldname: [{ type: Input }],
    errormessages: [{ type: Input }],
    gridGlobalRequiredValidation: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXBhZ2UtZXJyb3JzLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXBhZ2UtZXJyb3JzL2R4Yy1wYWdlLWVycm9ycy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFXakQsTUFBTSxPQUFPLHNCQUFzQjtJQVJuQztRQXFCRSxpQkFBWSxHQUFHLEdBQWEsRUFBRTtZQUM1QixPQUFPLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUM7aUJBQ3BDLEdBQUcsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLElBQUksQ0FBQyxVQUFVLEVBQUUsQ0FBQyxDQUFDO1FBQ3JDLENBQUMsQ0FBQTtJQVVILENBQUM7SUFuQkMsZ0JBQWdCO1FBQ2QsT0FBTyxJQUFJLENBQUMsT0FBTztZQUNqQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU07WUFDbkIsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQ2pELENBQUM7SUFPTyxVQUFVO1FBQ2hCLElBQUksSUFBSSxDQUFDLGFBQWEsQ0FBQyxVQUFVLEdBQUMsSUFBSSxDQUFDLFNBQVMsQ0FBQyxFQUFFO1lBQ2pELE9BQU8sSUFBSSxDQUFDLGFBQWEsQ0FBQyxVQUFVLEdBQUMsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDO1NBQ3REO2FBQ0k7WUFDSCxPQUFPLElBQUksQ0FBQyw0QkFBNEIsQ0FBRTtTQUMzQztJQUNILENBQUM7OztZQWpDRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtnQkFDM0IsUUFBUSxFQUFFOzs7O0VBSVY7YUFDRDs7O3NCQUdFLEtBQUs7d0JBRUwsS0FBSzs0QkFDTCxLQUFLOzJDQUNMLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEFic3RyYWN0Q29udHJvbERpcmVjdGl2ZSwgQWJzdHJhY3RDb250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc2hvdy1lcnJvcnMnLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgIDx1bCAqbmdJZj1cInNob3VsZFNob3dFcnJvcnMoKVwiPlxyXG4gICAgIDxsaSBzdHlsZT1cImNvbG9yOiByZWRcIiAqbmdGb3I9XCJsZXQgZXJyb3Igb2YgbGlzdE9mRXJyb3JzKClcIj57e2Vycm9yfX08L2xpPlxyXG4gICA8L3VsPlxyXG4gYCxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1BhZ2VFcnJvcnNDb21wb25lbnQge1xyXG5cclxuICBASW5wdXQoKVxyXG4gIHByaXZhdGUgY29udHJvbDogQWJzdHJhY3RDb250cm9sRGlyZWN0aXZlIHwgQWJzdHJhY3RDb250cm9sO1xyXG4gIEBJbnB1dCgpIGZpZWxkbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGVycm9ybWVzc2FnZXM6IGFueTtcclxuICBASW5wdXQoKSBncmlkR2xvYmFsUmVxdWlyZWRWYWxpZGF0aW9uOiBzdHJpbmc7XHJcbiAgc2hvdWxkU2hvd0Vycm9ycygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLmNvbnRyb2wgJiZcclxuICAgICAgdGhpcy5jb250cm9sLmVycm9ycyAmJlxyXG4gICAgICAodGhpcy5jb250cm9sLmRpcnR5IHx8IHRoaXMuY29udHJvbC50b3VjaGVkKTtcclxuICB9XHJcblxyXG4gIGxpc3RPZkVycm9ycyA9ICgpOiBzdHJpbmdbXSA9PiB7XHJcbiAgICByZXR1cm4gT2JqZWN0LmtleXModGhpcy5jb250cm9sLmVycm9ycylcclxuICAgICAgLm1hcChmaWVsZCA9PiB0aGlzLmdldE1lc3NhZ2UoKSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1lc3NhZ2UoKSB7XHJcbiAgICBpZiAodGhpcy5lcnJvcm1lc3NhZ2VzWyd2YWxpZGF0ZScrdGhpcy5maWVsZG5hbWVdKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmVycm9ybWVzc2FnZXNbJ3ZhbGlkYXRlJyt0aGlzLmZpZWxkbmFtZV07XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ3JpZEdsb2JhbFJlcXVpcmVkVmFsaWRhdGlvbiA7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==