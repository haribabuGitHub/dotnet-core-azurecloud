/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/scroll.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { Router } from "@angular/router";
import * as i0 from "@angular/core";
import * as i1 from "@angular/router";
var ScrollService = /** @class */ (function () {
    function ScrollService(router) {
        this.router = router;
    }
    /**
     * @param {?} path
     * @return {?}
     */
    ScrollService.prototype.scrollTo = /**
     * @param {?} path
     * @return {?}
     */
    function (path) {
        var _a = this.__getUrlAndElementId(path), url = _a.url, elementId = _a.elementId;
        console.log("url : ", url);
        console.log("element id : ", elementId);
        if (url) {
            this.router.navigate([url]);
            if (elementId) {
                this.scrollToElementById(elementId);
            }
        }
    };
    /**
     * @private
     * @param {?} path
     * @return {?}
     */
    ScrollService.prototype.__getUrlAndElementId = /**
     * @private
     * @param {?} path
     * @return {?}
     */
    function (path) {
        /** @type {?} */
        var splits = path.split('#');
        return {
            url: splits[0],
            elementId: splits[1]
        };
    };
    /**
     * @param {?} id
     * @return {?}
     */
    ScrollService.prototype.scrollToElementById = /**
     * @param {?} id
     * @return {?}
     */
    function (id) {
        /** @type {?} */
        var element = this.__getElementById(id);
        if (element) {
            this.scrollToElement(element);
        }
    };
    /**
     * @private
     * @param {?} id
     * @return {?}
     */
    ScrollService.prototype.__getElementById = /**
     * @private
     * @param {?} id
     * @return {?}
     */
    function (id) {
        console.log("element id : ", id);
        /** @type {?} */
        var element = (/** @type {?} */ (document.querySelector("#" + id)));
        return element;
    };
    /**
     * @param {?} element
     * @return {?}
     */
    ScrollService.prototype.scrollToElement = /**
     * @param {?} element
     * @return {?}
     */
    function (element) {
        element.scrollIntoView({ behavior: "smooth" });
    };
    ScrollService.decorators = [
        { type: Injectable, args: [{
                    providedIn: "root"
                },] }
    ];
    /** @nocollapse */
    ScrollService.ctorParameters = function () { return [
        { type: Router }
    ]; };
    /** @nocollapse */ ScrollService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ScrollService_Factory() { return new ScrollService(i0.ɵɵinject(i1.Router)); }, token: ScrollService, providedIn: "root" });
    return ScrollService;
}());
export { ScrollService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ScrollService.prototype.router;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9zY3JvbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLGlCQUFpQixDQUFDOzs7QUFFekM7SUFJRSx1QkFBb0IsTUFBYztRQUFkLFdBQU0sR0FBTixNQUFNLENBQVE7SUFBRyxDQUFDOzs7OztJQUN0QyxnQ0FBUTs7OztJQUFSLFVBQVMsSUFBWTtRQUNiLElBQUEsb0NBQW9ELEVBQWxELFlBQUcsRUFBRSx3QkFBNkM7UUFDMUQsT0FBTyxDQUFDLEdBQUcsQ0FBQyxRQUFRLEVBQUUsR0FBRyxDQUFDLENBQUM7UUFDM0IsT0FBTyxDQUFDLEdBQUcsQ0FBQyxlQUFlLEVBQUUsU0FBUyxDQUFDLENBQUM7UUFFeEMsSUFBSSxHQUFHLEVBQUU7WUFDUCxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7WUFDNUIsSUFBSSxTQUFTLEVBQUU7Z0JBQ2IsSUFBSSxDQUFDLG1CQUFtQixDQUFDLFNBQVMsQ0FBQyxDQUFDO2FBQ3JDO1NBQ0Y7SUFDSCxDQUFDOzs7Ozs7SUFFTyw0Q0FBb0I7Ozs7O0lBQTVCLFVBQTZCLElBQVk7O1lBQ2pDLE1BQU0sR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQztRQUM5QixPQUFPO1lBQ0wsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDLENBQUM7WUFDZCxTQUFTLEVBQUUsTUFBTSxDQUFDLENBQUMsQ0FBQztTQUNyQixDQUFBO0lBQ0gsQ0FBQzs7Ozs7SUFFRCwyQ0FBbUI7Ozs7SUFBbkIsVUFBb0IsRUFBVTs7WUFDdEIsT0FBTyxHQUFHLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxFQUFFLENBQUM7UUFDekMsSUFBRyxPQUFPLEVBQUM7WUFDVCxJQUFJLENBQUMsZUFBZSxDQUFDLE9BQU8sQ0FBQyxDQUFDO1NBQy9CO0lBQ0gsQ0FBQzs7Ozs7O0lBRU8sd0NBQWdCOzs7OztJQUF4QixVQUF5QixFQUFVO1FBQ2pDLE9BQU8sQ0FBQyxHQUFHLENBQUMsZUFBZSxFQUFFLEVBQUUsQ0FBQyxDQUFDOztZQUMzQixPQUFPLEdBQUcsbUJBQWEsUUFBUSxDQUFDLGFBQWEsQ0FBQyxNQUFJLEVBQUksQ0FBQyxFQUFBO1FBQzdELE9BQU8sT0FBTyxDQUFDO0lBQ2pCLENBQUM7Ozs7O0lBRUQsdUNBQWU7Ozs7SUFBZixVQUFnQixPQUFvQjtRQUNsQyxPQUFPLENBQUMsY0FBYyxDQUFDLEVBQUMsUUFBUSxFQUFDLFFBQVEsRUFBQyxDQUFDLENBQUM7SUFDOUMsQ0FBQzs7Z0JBekNGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBSlEsTUFBTTs7O3dCQURmO0NBNkNDLEFBMUNELElBMENDO1NBdkNZLGFBQWE7Ozs7OztJQUNaLCtCQUFzQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgUm91dGVyIH0gZnJvbSBcIkBhbmd1bGFyL3JvdXRlclwiO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46IFwicm9vdFwiXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTY3JvbGxTZXJ2aWNlIHtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHJvdXRlcjogUm91dGVyKSB7fVxyXG4gIHNjcm9sbFRvKHBhdGg6IHN0cmluZykge1xyXG4gICAgY29uc3QgeyB1cmwsIGVsZW1lbnRJZCB9ID0gdGhpcy5fX2dldFVybEFuZEVsZW1lbnRJZChwYXRoKTtcclxuICAgIGNvbnNvbGUubG9nKFwidXJsIDogXCIsIHVybCk7XHJcbiAgICBjb25zb2xlLmxvZyhcImVsZW1lbnQgaWQgOiBcIiwgZWxlbWVudElkKTtcclxuXHJcbiAgICBpZiAodXJsKSB7XHJcbiAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlKFt1cmxdKTtcclxuICAgICAgaWYgKGVsZW1lbnRJZCkge1xyXG4gICAgICAgIHRoaXMuc2Nyb2xsVG9FbGVtZW50QnlJZChlbGVtZW50SWQpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIF9fZ2V0VXJsQW5kRWxlbWVudElkKHBhdGg6IHN0cmluZykge1xyXG4gICAgY29uc3Qgc3BsaXRzID0gcGF0aC5zcGxpdCgnIycpO1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgdXJsOiBzcGxpdHNbMF0sXHJcbiAgICAgIGVsZW1lbnRJZDogc3BsaXRzWzFdXHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzY3JvbGxUb0VsZW1lbnRCeUlkKGlkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGVsZW1lbnQgPSB0aGlzLl9fZ2V0RWxlbWVudEJ5SWQoaWQpO1xyXG4gICAgaWYoZWxlbWVudCl7XHJcbiAgICAgIHRoaXMuc2Nyb2xsVG9FbGVtZW50KGVsZW1lbnQpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBfX2dldEVsZW1lbnRCeUlkKGlkOiBzdHJpbmcpOiBIVE1MRWxlbWVudCB7XHJcbiAgICBjb25zb2xlLmxvZyhcImVsZW1lbnQgaWQgOiBcIiwgaWQpO1xyXG4gICAgY29uc3QgZWxlbWVudCA9IDxIVE1MRWxlbWVudD5kb2N1bWVudC5xdWVyeVNlbGVjdG9yKGAjJHtpZH1gKTtcclxuICAgIHJldHVybiBlbGVtZW50O1xyXG4gIH1cclxuXHJcbiAgc2Nyb2xsVG9FbGVtZW50KGVsZW1lbnQ6IEhUTUxFbGVtZW50KSB7XHJcbiAgICBlbGVtZW50LnNjcm9sbEludG9WaWV3KHtiZWhhdmlvcjpcInNtb290aFwifSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==