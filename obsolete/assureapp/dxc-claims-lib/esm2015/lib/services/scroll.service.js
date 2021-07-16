/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/scroll.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { Router } from "@angular/router";
import * as i0 from "@angular/core";
import * as i1 from "@angular/router";
export class ScrollService {
    /**
     * @param {?} router
     */
    constructor(router) {
        this.router = router;
    }
    /**
     * @param {?} path
     * @return {?}
     */
    scrollTo(path) {
        const { url, elementId } = this.__getUrlAndElementId(path);
        console.log("url : ", url);
        console.log("element id : ", elementId);
        if (url) {
            this.router.navigate([url]);
            if (elementId) {
                this.scrollToElementById(elementId);
            }
        }
    }
    /**
     * @private
     * @param {?} path
     * @return {?}
     */
    __getUrlAndElementId(path) {
        /** @type {?} */
        const splits = path.split('#');
        return {
            url: splits[0],
            elementId: splits[1]
        };
    }
    /**
     * @param {?} id
     * @return {?}
     */
    scrollToElementById(id) {
        /** @type {?} */
        const element = this.__getElementById(id);
        if (element) {
            this.scrollToElement(element);
        }
    }
    /**
     * @private
     * @param {?} id
     * @return {?}
     */
    __getElementById(id) {
        console.log("element id : ", id);
        /** @type {?} */
        const element = (/** @type {?} */ (document.querySelector(`#${id}`)));
        return element;
    }
    /**
     * @param {?} element
     * @return {?}
     */
    scrollToElement(element) {
        element.scrollIntoView({ behavior: "smooth" });
    }
}
ScrollService.decorators = [
    { type: Injectable, args: [{
                providedIn: "root"
            },] }
];
/** @nocollapse */
ScrollService.ctorParameters = () => [
    { type: Router }
];
/** @nocollapse */ ScrollService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ScrollService_Factory() { return new ScrollService(i0.ɵɵinject(i1.Router)); }, token: ScrollService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    ScrollService.prototype.router;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9zY3JvbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLGlCQUFpQixDQUFDOzs7QUFLekMsTUFBTSxPQUFPLGFBQWE7Ozs7SUFDeEIsWUFBb0IsTUFBYztRQUFkLFdBQU0sR0FBTixNQUFNLENBQVE7SUFBRyxDQUFDOzs7OztJQUN0QyxRQUFRLENBQUMsSUFBWTtjQUNiLEVBQUUsR0FBRyxFQUFFLFNBQVMsRUFBRSxHQUFHLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxJQUFJLENBQUM7UUFDMUQsT0FBTyxDQUFDLEdBQUcsQ0FBQyxRQUFRLEVBQUUsR0FBRyxDQUFDLENBQUM7UUFDM0IsT0FBTyxDQUFDLEdBQUcsQ0FBQyxlQUFlLEVBQUUsU0FBUyxDQUFDLENBQUM7UUFFeEMsSUFBSSxHQUFHLEVBQUU7WUFDUCxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7WUFDNUIsSUFBSSxTQUFTLEVBQUU7Z0JBQ2IsSUFBSSxDQUFDLG1CQUFtQixDQUFDLFNBQVMsQ0FBQyxDQUFDO2FBQ3JDO1NBQ0Y7SUFDSCxDQUFDOzs7Ozs7SUFFTyxvQkFBb0IsQ0FBQyxJQUFZOztjQUNqQyxNQUFNLEdBQUcsSUFBSSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUM7UUFDOUIsT0FBTztZQUNMLEdBQUcsRUFBRSxNQUFNLENBQUMsQ0FBQyxDQUFDO1lBQ2QsU0FBUyxFQUFFLE1BQU0sQ0FBQyxDQUFDLENBQUM7U0FDckIsQ0FBQTtJQUNILENBQUM7Ozs7O0lBRUQsbUJBQW1CLENBQUMsRUFBVTs7Y0FDdEIsT0FBTyxHQUFHLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxFQUFFLENBQUM7UUFDekMsSUFBRyxPQUFPLEVBQUM7WUFDVCxJQUFJLENBQUMsZUFBZSxDQUFDLE9BQU8sQ0FBQyxDQUFDO1NBQy9CO0lBQ0gsQ0FBQzs7Ozs7O0lBRU8sZ0JBQWdCLENBQUMsRUFBVTtRQUNqQyxPQUFPLENBQUMsR0FBRyxDQUFDLGVBQWUsRUFBRSxFQUFFLENBQUMsQ0FBQzs7Y0FDM0IsT0FBTyxHQUFHLG1CQUFhLFFBQVEsQ0FBQyxhQUFhLENBQUMsSUFBSSxFQUFFLEVBQUUsQ0FBQyxFQUFBO1FBQzdELE9BQU8sT0FBTyxDQUFDO0lBQ2pCLENBQUM7Ozs7O0lBRUQsZUFBZSxDQUFDLE9BQW9CO1FBQ2xDLE9BQU8sQ0FBQyxjQUFjLENBQUMsRUFBQyxRQUFRLEVBQUMsUUFBUSxFQUFDLENBQUMsQ0FBQztJQUM5QyxDQUFDOzs7WUF6Q0YsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7O1lBSlEsTUFBTTs7Ozs7Ozs7SUFNRCwrQkFBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFJvdXRlciB9IGZyb20gXCJAYW5ndWxhci9yb3V0ZXJcIjtcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiBcInJvb3RcIlxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2Nyb2xsU2VydmljZSB7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSByb3V0ZXI6IFJvdXRlcikge31cclxuICBzY3JvbGxUbyhwYXRoOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IHsgdXJsLCBlbGVtZW50SWQgfSA9IHRoaXMuX19nZXRVcmxBbmRFbGVtZW50SWQocGF0aCk7XHJcbiAgICBjb25zb2xlLmxvZyhcInVybCA6IFwiLCB1cmwpO1xyXG4gICAgY29uc29sZS5sb2coXCJlbGVtZW50IGlkIDogXCIsIGVsZW1lbnRJZCk7XHJcblxyXG4gICAgaWYgKHVybCkge1xyXG4gICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZShbdXJsXSk7XHJcbiAgICAgIGlmIChlbGVtZW50SWQpIHtcclxuICAgICAgICB0aGlzLnNjcm9sbFRvRWxlbWVudEJ5SWQoZWxlbWVudElkKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBfX2dldFVybEFuZEVsZW1lbnRJZChwYXRoOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IHNwbGl0cyA9IHBhdGguc3BsaXQoJyMnKTtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIHVybDogc3BsaXRzWzBdLFxyXG4gICAgICBlbGVtZW50SWQ6IHNwbGl0c1sxXVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2Nyb2xsVG9FbGVtZW50QnlJZChpZDogc3RyaW5nKSB7XHJcbiAgICBjb25zdCBlbGVtZW50ID0gdGhpcy5fX2dldEVsZW1lbnRCeUlkKGlkKTtcclxuICAgIGlmKGVsZW1lbnQpe1xyXG4gICAgICB0aGlzLnNjcm9sbFRvRWxlbWVudChlbGVtZW50KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgX19nZXRFbGVtZW50QnlJZChpZDogc3RyaW5nKTogSFRNTEVsZW1lbnQge1xyXG4gICAgY29uc29sZS5sb2coXCJlbGVtZW50IGlkIDogXCIsIGlkKTtcclxuICAgIGNvbnN0IGVsZW1lbnQgPSA8SFRNTEVsZW1lbnQ+ZG9jdW1lbnQucXVlcnlTZWxlY3RvcihgIyR7aWR9YCk7XHJcbiAgICByZXR1cm4gZWxlbWVudDtcclxuICB9XHJcblxyXG4gIHNjcm9sbFRvRWxlbWVudChlbGVtZW50OiBIVE1MRWxlbWVudCkge1xyXG4gICAgZWxlbWVudC5zY3JvbGxJbnRvVmlldyh7YmVoYXZpb3I6XCJzbW9vdGhcIn0pO1xyXG4gIH1cclxufVxyXG4iXX0=