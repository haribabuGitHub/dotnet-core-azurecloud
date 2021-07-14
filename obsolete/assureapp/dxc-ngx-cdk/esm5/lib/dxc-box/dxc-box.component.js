/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-box/dxc-box.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { css } from "emotion";
import { CssUtils } from '../utils';
var DxcBoxComponent = /** @class */ (function () {
    function DxcBoxComponent(utils) {
        this.utils = utils;
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "fit-content"
        };
        this.defaultInputs = new BehaviorSubject({
            display: 'inline-flex',
            shadowDepth: '2',
            margin: null,
            padding: null,
            size: null
        });
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcBoxComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["width:unset"], ["width:unset"])));
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcBoxComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        /** @type {?} */
        var inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        function (result, item) {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(tslib_1.__assign({}, this.defaultInputs.getValue(), inputs));
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @return {?}
     */
    DxcBoxComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcBoxComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n  \n      ", "\n      ", "\n      ", "\n      ", "\n    "], ["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n  \n      ", "\n      ", "\n      ", "\n      ", "\n    "])), inputs.display, this.utils.getBoxShadow(inputs.shadowDepth), this.utils.getMargins(inputs.margin), this.utils.getPaddings(inputs.padding), this.calculateWidth(inputs));
    };
    DxcBoxComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-box',
                    template: "<ng-content></ng-content>\r\n",
                    providers: [CssUtils],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DxcBoxComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcBoxComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        shadowDepth: [{ type: Input }],
        display: [{ type: Input }],
        margin: [{ type: Input }],
        padding: [{ type: Input }],
        size: [{ type: Input }]
    };
    return DxcBoxComponent;
}());
export { DxcBoxComponent };
if (false) {
    /** @type {?} */
    DxcBoxComponent.prototype.className;
    /** @type {?} */
    DxcBoxComponent.prototype.shadowDepth;
    /** @type {?} */
    DxcBoxComponent.prototype.display;
    /** @type {?} */
    DxcBoxComponent.prototype.margin;
    /** @type {?} */
    DxcBoxComponent.prototype.padding;
    /** @type {?} */
    DxcBoxComponent.prototype.size;
    /** @type {?} */
    DxcBoxComponent.prototype.sizes;
    /** @type {?} */
    DxcBoxComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcBoxComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWJveC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYm94L2R4Yy1ib3guY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFpQixXQUFXLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDckYsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEM7SUFzREUseUJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBdkNsQyxVQUFLLEdBQUc7WUFDUCxLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsTUFBTTtZQUNsQixVQUFVLEVBQUUsYUFBYTtTQUMxQixDQUFDO1FBRUYsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxPQUFPLEVBQUUsYUFBYTtZQUN0QixXQUFXLEVBQUcsR0FBRztZQUNqQixNQUFNLEVBQUUsSUFBSTtZQUNaLE9BQU8sRUFBRSxJQUFJO1lBQ2IsSUFBSSxFQUFFLElBQUk7U0FDWCxDQUFDLENBQUM7SUF5Qm9DLENBQUM7Ozs7O0lBdkJ4Qyx3Q0FBYzs7OztJQUFkLFVBQWUsTUFBTTtRQUNuQixJQUFJLE1BQU0sQ0FBQyxJQUFJLEtBQUssU0FBUyxJQUFJLE1BQU0sQ0FBQyxJQUFJLEtBQUssSUFBSSxFQUFDO1lBQ3BELE9BQU8sR0FBRyx3RkFBQSxhQUFhLEtBQUE7U0FDeEI7UUFFRCxJQUFJLE1BQU0sQ0FBQyxJQUFJLEtBQUssWUFBWSxFQUFFO1lBQ2hDLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLEtBQUssRUFBRSxNQUFNLENBQUMsQ0FBQztTQUN0RDtRQUNELE9BQU8sR0FBRyx1R0FBQSxpQkFDQyxFQUF1QixTQUNqQyxLQURVLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxFQUNoQztJQUNKLENBQUM7Ozs7O0lBRUQscUNBQVc7Ozs7SUFBWCxVQUFZLE9BQXNCOztZQUN4QixNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNOzs7OztRQUFDLFVBQUMsTUFBTSxFQUFFLElBQUk7WUFDeEQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxzQkFBTyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFNLE1BQU0sRUFBRSxDQUFDO1FBQzFFLElBQUksQ0FBQyxTQUFTLEdBQUcsS0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUcsQ0FBQztJQUM1RSxDQUFDOzs7O0lBS0Qsa0NBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRUQseUNBQWU7Ozs7SUFBZixVQUFnQixNQUFNO1FBQ3BCLE9BQU8sR0FBRyxpTkFBQSxtQkFDRyxFQUFjLG1FQUl2QixFQUE0QyxVQUM1QyxFQUFxQyxVQUNyQyxFQUF1QyxVQUN2QyxFQUEyQixRQUM5QixLQVJZLE1BQU0sQ0FBQyxPQUFPLEVBSXZCLElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLE1BQU0sQ0FBQyxXQUFXLENBQUMsRUFDM0MsSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUNwQyxJQUFJLENBQUMsS0FBSyxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLEVBQ3RDLElBQUksQ0FBQyxjQUFjLENBQUMsTUFBTSxDQUFDLEVBQzdCO0lBQ0osQ0FBQzs7Z0JBdkVGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsU0FBUztvQkFDbkIseUNBQXVDO29CQUV2QyxTQUFTLEVBQUcsQ0FBQyxRQUFRLENBQUM7O2lCQUN2Qjs7OztnQkFOUSxRQUFROzs7NEJBUWQsV0FBVyxTQUFDLE9BQU87OEJBQ25CLEtBQUs7MEJBQ0wsS0FBSzt5QkFDTCxLQUFLOzBCQUNMLEtBQUs7dUJBQ0wsS0FBSzs7SUE0RFIsc0JBQUM7Q0FBQSxBQXhFRCxJQXdFQztTQWxFWSxlQUFlOzs7SUFDMUIsb0NBQWdDOztJQUNoQyxzQ0FBNkI7O0lBQzdCLGtDQUF3Qjs7SUFDeEIsaUNBQXFCOztJQUNyQixrQ0FBc0I7O0lBQ3RCLCtCQUFzQjs7SUFHckIsZ0NBTUM7O0lBRUYsd0NBTUc7Ozs7O0lBeUJTLGdDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgU2ltcGxlQ2hhbmdlcywgSG9zdEJpbmRpbmcgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSAnLi4vdXRpbHMnO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1ib3gnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtYm94LmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtYm94LmNvbXBvbmVudC5jc3MnXSxcclxuICBwcm92aWRlcnMgOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNCb3hDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASW5wdXQoKSBzaGFkb3dEZXB0aDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGRpc3BsYXk6c3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG5cclxuICAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI2MHB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwiZml0LWNvbnRlbnRcIlxyXG4gIH07XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgZGlzcGxheTogJ2lubGluZS1mbGV4JyxcclxuICAgIHNoYWRvd0RlcHRoIDogJzInLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIHNpemU6IG51bGxcclxuICB9KTtcclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IHVuZGVmaW5lZCB8fCBpbnB1dHMuc2l6ZSA9PT0gbnVsbCl7XHJcbiAgICAgIHJldHVybiBjc3Ngd2lkdGg6dW5zZXRgXHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0cy5zaXplICE9PSBcImZpdENvbnRlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4uIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi4gaW5wdXRzfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogJHtpbnB1dHMuZGlzcGxheX07XHJcbiAgICAgIGJvcmRlci1yYWRpdXM6IDRweDtcclxuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICBcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhpbnB1dHMuc2hhZG93RGVwdGgpIH1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbikgfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpIH1cclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=