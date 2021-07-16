(function (global, factory) {
    typeof exports === 'object' && typeof module !== 'undefined' ? factory(exports, require('@angular/core'), require('@angular/common'), require('rxjs'), require('emotion'), require('@angular/cdk/coercion'), require('@angular/material'), require('@angular/platform-browser/animations'), require('@angular/forms'), require('moment'), require('@angular/material/datepicker'), require('@material-extended/mde'), require('@angular/material-moment-adapter'), require('ng-click-outside'), require('@angular/cdk/drag-drop'), require('util'), require('@angular/material/select'), require('events'), require('@angular/cdk/bidi'), require('@angular/cdk/collections'), require('rxjs/operators')) :
    typeof define === 'function' && define.amd ? define('dxc-ngx-cdk', ['exports', '@angular/core', '@angular/common', 'rxjs', 'emotion', '@angular/cdk/coercion', '@angular/material', '@angular/platform-browser/animations', '@angular/forms', 'moment', '@angular/material/datepicker', '@material-extended/mde', '@angular/material-moment-adapter', 'ng-click-outside', '@angular/cdk/drag-drop', 'util', '@angular/material/select', 'events', '@angular/cdk/bidi', '@angular/cdk/collections', 'rxjs/operators'], factory) :
    (global = global || self, factory(global['dxc-ngx-cdk'] = {}, global.ng.core, global.ng.common, global.rxjs, global.emotion, global.ng.cdk.coercion, global.ng.material, global.ng.platformBrowser.animations, global.ng.forms, global.momentImported, global.ng.material.datepicker, global.mde, global.ng.materialMomentAdapter, global.ngClickOutside, global.ng.cdk.dragDrop, global.util, global.ng.material.select, global.events, global.ng.cdk.bidi, global.ng.cdk.collections, global.rxjs.operators));
}(this, (function (exports, core, common, rxjs, emotion, coercion, material, animations, forms, momentImported, datepicker, mde, materialMomentAdapter, ngClickOutside, dragDrop, util, select, events, bidi, collections, operators) { 'use strict';

    /*! *****************************************************************************
    Copyright (c) Microsoft Corporation.

    Permission to use, copy, modify, and/or distribute this software for any
    purpose with or without fee is hereby granted.

    THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
    REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY
    AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
    INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM
    LOSS OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR
    OTHER TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR
    PERFORMANCE OF THIS SOFTWARE.
    ***************************************************************************** */
    /* global Reflect, Promise */

    var extendStatics = function(d, b) {
        extendStatics = Object.setPrototypeOf ||
            ({ __proto__: [] } instanceof Array && function (d, b) { d.__proto__ = b; }) ||
            function (d, b) { for (var p in b) if (b.hasOwnProperty(p)) d[p] = b[p]; };
        return extendStatics(d, b);
    };

    function __extends(d, b) {
        extendStatics(d, b);
        function __() { this.constructor = d; }
        d.prototype = b === null ? Object.create(b) : (__.prototype = b.prototype, new __());
    }

    var __assign = function() {
        __assign = Object.assign || function __assign(t) {
            for (var s, i = 1, n = arguments.length; i < n; i++) {
                s = arguments[i];
                for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p)) t[p] = s[p];
            }
            return t;
        };
        return __assign.apply(this, arguments);
    };

    function __rest(s, e) {
        var t = {};
        for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p) && e.indexOf(p) < 0)
            t[p] = s[p];
        if (s != null && typeof Object.getOwnPropertySymbols === "function")
            for (var i = 0, p = Object.getOwnPropertySymbols(s); i < p.length; i++) {
                if (e.indexOf(p[i]) < 0 && Object.prototype.propertyIsEnumerable.call(s, p[i]))
                    t[p[i]] = s[p[i]];
            }
        return t;
    }

    function __decorate(decorators, target, key, desc) {
        var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
        if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
        else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
        return c > 3 && r && Object.defineProperty(target, key, r), r;
    }

    function __param(paramIndex, decorator) {
        return function (target, key) { decorator(target, key, paramIndex); }
    }

    function __metadata(metadataKey, metadataValue) {
        if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(metadataKey, metadataValue);
    }

    function __awaiter(thisArg, _arguments, P, generator) {
        function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
        return new (P || (P = Promise))(function (resolve, reject) {
            function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
            function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
            function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
            step((generator = generator.apply(thisArg, _arguments || [])).next());
        });
    }

    function __generator(thisArg, body) {
        var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g;
        return g = { next: verb(0), "throw": verb(1), "return": verb(2) }, typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
        function verb(n) { return function (v) { return step([n, v]); }; }
        function step(op) {
            if (f) throw new TypeError("Generator is already executing.");
            while (_) try {
                if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
                if (y = 0, t) op = [op[0] & 2, t.value];
                switch (op[0]) {
                    case 0: case 1: t = op; break;
                    case 4: _.label++; return { value: op[1], done: false };
                    case 5: _.label++; y = op[1]; op = [0]; continue;
                    case 7: op = _.ops.pop(); _.trys.pop(); continue;
                    default:
                        if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                        if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                        if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                        if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                        if (t[2]) _.ops.pop();
                        _.trys.pop(); continue;
                }
                op = body.call(thisArg, _);
            } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
            if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
        }
    }

    function __createBinding(o, m, k, k2) {
        if (k2 === undefined) k2 = k;
        o[k2] = m[k];
    }

    function __exportStar(m, exports) {
        for (var p in m) if (p !== "default" && !exports.hasOwnProperty(p)) exports[p] = m[p];
    }

    function __values(o) {
        var s = typeof Symbol === "function" && Symbol.iterator, m = s && o[s], i = 0;
        if (m) return m.call(o);
        if (o && typeof o.length === "number") return {
            next: function () {
                if (o && i >= o.length) o = void 0;
                return { value: o && o[i++], done: !o };
            }
        };
        throw new TypeError(s ? "Object is not iterable." : "Symbol.iterator is not defined.");
    }

    function __read(o, n) {
        var m = typeof Symbol === "function" && o[Symbol.iterator];
        if (!m) return o;
        var i = m.call(o), r, ar = [], e;
        try {
            while ((n === void 0 || n-- > 0) && !(r = i.next()).done) ar.push(r.value);
        }
        catch (error) { e = { error: error }; }
        finally {
            try {
                if (r && !r.done && (m = i["return"])) m.call(i);
            }
            finally { if (e) throw e.error; }
        }
        return ar;
    }

    function __spread() {
        for (var ar = [], i = 0; i < arguments.length; i++)
            ar = ar.concat(__read(arguments[i]));
        return ar;
    }

    function __spreadArrays() {
        for (var s = 0, i = 0, il = arguments.length; i < il; i++) s += arguments[i].length;
        for (var r = Array(s), k = 0, i = 0; i < il; i++)
            for (var a = arguments[i], j = 0, jl = a.length; j < jl; j++, k++)
                r[k] = a[j];
        return r;
    };

    function __await(v) {
        return this instanceof __await ? (this.v = v, this) : new __await(v);
    }

    function __asyncGenerator(thisArg, _arguments, generator) {
        if (!Symbol.asyncIterator) throw new TypeError("Symbol.asyncIterator is not defined.");
        var g = generator.apply(thisArg, _arguments || []), i, q = [];
        return i = {}, verb("next"), verb("throw"), verb("return"), i[Symbol.asyncIterator] = function () { return this; }, i;
        function verb(n) { if (g[n]) i[n] = function (v) { return new Promise(function (a, b) { q.push([n, v, a, b]) > 1 || resume(n, v); }); }; }
        function resume(n, v) { try { step(g[n](v)); } catch (e) { settle(q[0][3], e); } }
        function step(r) { r.value instanceof __await ? Promise.resolve(r.value.v).then(fulfill, reject) : settle(q[0][2], r); }
        function fulfill(value) { resume("next", value); }
        function reject(value) { resume("throw", value); }
        function settle(f, v) { if (f(v), q.shift(), q.length) resume(q[0][0], q[0][1]); }
    }

    function __asyncDelegator(o) {
        var i, p;
        return i = {}, verb("next"), verb("throw", function (e) { throw e; }), verb("return"), i[Symbol.iterator] = function () { return this; }, i;
        function verb(n, f) { i[n] = o[n] ? function (v) { return (p = !p) ? { value: __await(o[n](v)), done: n === "return" } : f ? f(v) : v; } : f; }
    }

    function __asyncValues(o) {
        if (!Symbol.asyncIterator) throw new TypeError("Symbol.asyncIterator is not defined.");
        var m = o[Symbol.asyncIterator], i;
        return m ? m.call(o) : (o = typeof __values === "function" ? __values(o) : o[Symbol.iterator](), i = {}, verb("next"), verb("throw"), verb("return"), i[Symbol.asyncIterator] = function () { return this; }, i);
        function verb(n) { i[n] = o[n] && function (v) { return new Promise(function (resolve, reject) { v = o[n](v), settle(resolve, reject, v.done, v.value); }); }; }
        function settle(resolve, reject, d, v) { Promise.resolve(v).then(function(v) { resolve({ value: v, done: d }); }, reject); }
    }

    function __makeTemplateObject(cooked, raw) {
        if (Object.defineProperty) { Object.defineProperty(cooked, "raw", { value: raw }); } else { cooked.raw = raw; }
        return cooked;
    };

    function __importStar(mod) {
        if (mod && mod.__esModule) return mod;
        var result = {};
        if (mod != null) for (var k in mod) if (Object.hasOwnProperty.call(mod, k)) result[k] = mod[k];
        result.default = mod;
        return result;
    }

    function __importDefault(mod) {
        return (mod && mod.__esModule) ? mod : { default: mod };
    }

    function __classPrivateFieldGet(receiver, privateMap) {
        if (!privateMap.has(receiver)) {
            throw new TypeError("attempted to get private field on non-instance");
        }
        return privateMap.get(receiver);
    }

    function __classPrivateFieldSet(receiver, privateMap, value) {
        if (!privateMap.has(receiver)) {
            throw new TypeError("attempted to set private field on non-instance");
        }
        privateMap.set(receiver, value);
        return value;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/scroll-spy/scroll-spy.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    ;
    var ScrollSpyDirective = /** @class */ (function () {
        function ScrollSpyDirective(_el) {
            this._el = _el;
            this.spiedTags = [];
            this.offset = 0;
            this.sectionChange = new core.EventEmitter();
        }
        ;
        /**
         * @param {?} event
         * @return {?}
         */
        ScrollSpyDirective.prototype.track = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            /** @type {?} */
            var currentSection;
            /** @type {?} */
            var children = this._el.nativeElement.children;
            /** @type {?} */
            var scrollTop = event.target.scrollingElement.scrollTop;
            /** @type {?} */
            var parentOffset = event.target.scrollingElement.offsetTop + this.offset;
            var _loop_1 = function (i) {
                /** @type {?} */
                var element = children[i];
                if (this_1.spiedTags.some((/**
                 * @param {?} spiedTag
                 * @return {?}
                 */
                function (spiedTag) { return spiedTag === element.tagName; }))) {
                    if ((element.offsetTop - parentOffset - 5) <= scrollTop) {
                        currentSection = element.id;
                    }
                }
            };
            var this_1 = this;
            for (var i = 0; i < children.length; i++) {
                _loop_1(i);
            }
            if (currentSection !== this.currentSection && currentSection !== undefined) {
                this.currentSection = currentSection.substr(currentSection.length - 1);
                this.sectionChange.emit(this.currentSection);
            }
        };
        ScrollSpyDirective.decorators = [
            { type: core.Directive, args: [{
                        selector: '[scroll-spy]',
                        host: { '(window:scroll)': 'track($event)' }
                    },] }
        ];
        /** @nocollapse */
        ScrollSpyDirective.ctorParameters = function () { return [
            { type: core.ElementRef }
        ]; };
        ScrollSpyDirective.propDecorators = {
            spiedTags: [{ type: core.Input }],
            offset: [{ type: core.Input }],
            sectionChange: [{ type: core.Output }]
        };
        return ScrollSpyDirective;
    }());
    if (false) {
        /** @type {?} */
        ScrollSpyDirective.prototype.spiedTags;
        /** @type {?} */
        ScrollSpyDirective.prototype.offset;
        /** @type {?} */
        ScrollSpyDirective.prototype.sectionChange;
        /**
         * @type {?}
         * @private
         */
        ScrollSpyDirective.prototype.currentSection;
        /**
         * @type {?}
         * @private
         */
        ScrollSpyDirective.prototype._el;
        /* Skipping unhandled member: ;*/
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/scroll-spy/scroll-spy.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ScrollSpyModule = /** @class */ (function () {
        function ScrollSpyModule() {
        }
        ScrollSpyModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [ScrollSpyDirective],
                        exports: [ScrollSpyDirective]
                    },] }
        ];
        return ScrollSpyModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/theme/theme.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ThemeService = /** @class */ (function () {
        function ThemeService() {
            this.themeChange = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        ThemeService.prototype.getTheme = /**
         * @return {?}
         */
        function () {
            return this.theme;
        };
        /**
         * @param {?} propName
         * @return {?}
         */
        ThemeService.prototype.getProperty = /**
         * @param {?} propName
         * @return {?}
         */
        function (propName) {
            return this.theme.properties[propName];
        };
        /**
         * @param {?} theme
         * @return {?}
         */
        ThemeService.prototype.registerTheme = /**
         * @param {?} theme
         * @return {?}
         */
        function (theme) {
            this.theme = theme;
            this.themeChange.emit(this.theme);
        };
        ThemeService.decorators = [
            { type: core.Injectable }
        ];
        /** @nocollapse */
        ThemeService.ctorParameters = function () { return []; };
        return ThemeService;
    }());
    if (false) {
        /** @type {?} */
        ThemeService.prototype.themeChange;
        /** @type {?} */
        ThemeService.prototype.theme;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/theme/theme.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ThemeDirective = /** @class */ (function () {
        function ThemeDirective(_elementRef, _themeService) {
            this._elementRef = _elementRef;
            this._themeService = _themeService;
            this._destroy$ = new rxjs.Subject();
        }
        /**
         * @return {?}
         */
        ThemeDirective.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.getTheme();
        };
        /**
         * @return {?}
         */
        ThemeDirective.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this._destroy$.next();
            this._destroy$.complete();
        };
        /**
         * @param {?} theme
         * @return {?}
         */
        ThemeDirective.prototype.updateTheme = /**
         * @param {?} theme
         * @return {?}
         */
        function (theme) {
            for (var key in theme.properties) {
                this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
            }
        };
        /**
         * @private
         * @return {?}
         */
        ThemeDirective.prototype.getTheme = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            if (this._themeService !== null && this._themeService !== undefined) {
                /** @type {?} */
                var active = this._themeService.getTheme();
                if (active) {
                    this.updateTheme(active);
                }
                this._themeService.themeChange
                    .subscribe((/**
                 * @param {?} theme
                 * @return {?}
                 */
                function (theme) {
                    _this.updateTheme(theme);
                }));
            }
        };
        ThemeDirective.decorators = [
            { type: core.Directive, args: [{
                        selector: '[theme]'
                    },] }
        ];
        /** @nocollapse */
        ThemeDirective.ctorParameters = function () { return [
            { type: core.ElementRef },
            { type: ThemeService, decorators: [{ type: core.Optional }, { type: core.Inject, args: ['ThemeService',] }] }
        ]; };
        return ThemeDirective;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        ThemeDirective.prototype._destroy$;
        /**
         * @type {?}
         * @private
         */
        ThemeDirective.prototype._elementRef;
        /**
         * @type {?}
         * @private
         */
        ThemeDirective.prototype._themeService;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/theme/theme.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ThemeModule = /** @class */ (function () {
        function ThemeModule() {
        }
        ThemeModule.decorators = [
            { type: core.NgModule, args: [{
                        imports: [common.CommonModule],
                        providers: [ThemeService],
                        declarations: [ThemeDirective],
                        exports: [ThemeDirective]
                    },] }
        ];
        return ThemeModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/variables.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var colors = {
        black: "#000000",
        lightBlack: "#212121",
        white: "#FFFFFF",
        darkWhite: "#EEEEEE",
        yellow: "#FFED00",
        darkGrey: "#666666",
        lightGrey: "#D9D9D9",
        darkRed: "#D0011B",
        lightRed: "#FF6161",
        //Alert colors
        lightBlue: "#CEE0F5",
        lightYellow: "#FCF2BD",
        lightPink: "#F9CFCF",
        lightGreen: "#DBF1C4"
    };
    /** @type {?} */
    var spaces = {
        xxsmall: "6px",
        xsmall: "16px",
        small: "24px",
        medium: "36px",
        large: "48px",
        xlarge: "64px",
        xxlarge: "100px"
    };
    /** @type {?} */
    var responsiveSizes = {
        mobileSmall: "320",
        mobileMedium: "375",
        mobileLarge: "425",
        tablet: "768",
        laptop: "1024",
        desktop: "1440"
    };

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/utils.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var CssUtils = /** @class */ (function () {
        function CssUtils() {
        }
        /**
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.getMargins = /**
         * @param {?} margin
         * @return {?}
         */
        function (margin) {
            return margin && typeof margin !== "object"
                ? emotion.css(templateObject_1 || (templateObject_1 = __makeTemplateObject(["\n          margin: ", ";\n        "], ["\n          margin: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_2 || (templateObject_2 = __makeTemplateObject(["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "], ["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "])), spaces[margin["left"]], spaces[margin["top"]], spaces[margin["right"]], spaces[margin["bottom"]]) : emotion.css(templateObject_3 || (templateObject_3 = __makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
        };
        /**
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.getTopMargin = /**
         * @param {?} margin
         * @return {?}
         */
        function (margin) {
            return margin && typeof margin !== "object"
                ? emotion.css(templateObject_4 || (templateObject_4 = __makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_5 || (templateObject_5 = __makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin["top"]]) : emotion.css(templateObject_6 || (templateObject_6 = __makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
        };
        /**
         * @param {?} padding
         * @return {?}
         */
        CssUtils.prototype.getPaddings = /**
         * @param {?} padding
         * @return {?}
         */
        function (padding) {
            return padding && typeof padding !== "object"
                ? emotion.css(templateObject_7 || (templateObject_7 = __makeTemplateObject(["\n          padding: ", ";\n        "], ["\n          padding: ", ";\n        "])), spaces[padding]) : padding && padding !== null
                ? emotion.css(templateObject_8 || (templateObject_8 = __makeTemplateObject(["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "], ["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "])), spaces[padding["left"]], spaces[padding["top"]], spaces[padding["right"]], spaces[padding["bottom"]]) : emotion.css(templateObject_9 || (templateObject_9 = __makeTemplateObject(["\n          padding: 0px;\n        "], ["\n          padding: 0px;\n        "])));
        };
        /**
         * @param {?} sizes
         * @param {?} inputs
         * @return {?}
         */
        CssUtils.prototype.calculateWidth = /**
         * @param {?} sizes
         * @param {?} inputs
         * @return {?}
         */
        function (sizes, inputs) {
            /** @type {?} */
            var width = sizes[inputs.size];
            /** @type {?} */
            var margins = "";
            if (inputs.size === "fillParent" && inputs.margin) {
                margins = this.getPaddingOrMargin(sizes, inputs.margin);
            }
            /** @type {?} */
            var paddings = "";
            if (inputs.padding) {
                paddings = this.getPaddingOrMargin(sizes, inputs.padding);
            }
            if (paddings || margins) {
                return emotion.css(templateObject_10 || (templateObject_10 = __makeTemplateObject(["\n        width: calc(", " ", " ", ");\n      "], ["\n        width: calc(", " ", " ", ");\n      "])), width, paddings, margins);
            }
            else {
                return emotion.css(templateObject_11 || (templateObject_11 = __makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), width);
            }
        };
        /**
         * @param {?} size
         * @param {?} paddingOrMargin
         * @return {?}
         */
        CssUtils.prototype.getPaddingOrMargin = /**
         * @param {?} size
         * @param {?} paddingOrMargin
         * @return {?}
         */
        function (size, paddingOrMargin) {
            /** @type {?} */
            var finalPaddingOrMargin = "";
            if (paddingOrMargin && typeof paddingOrMargin !== "object") {
                finalPaddingOrMargin =
                    " - " + spaces[paddingOrMargin] + " - " + spaces[paddingOrMargin];
            }
            else if (size) {
                if (!paddingOrMargin["right"] && paddingOrMargin["left"]) {
                    finalPaddingOrMargin = " - " + spaces[paddingOrMargin["left"]];
                }
                else if (!paddingOrMargin["left"] && paddingOrMargin["right"]) {
                    finalPaddingOrMargin = " - " + spaces[paddingOrMargin["right"]];
                }
                else if (paddingOrMargin["left"] && paddingOrMargin["right"]) {
                    finalPaddingOrMargin =
                        " - " +
                            spaces[paddingOrMargin["left"]] +
                            " - " +
                            spaces[paddingOrMargin["right"]];
                }
            }
            return finalPaddingOrMargin;
        };
        /**
         * @param {?} size
         * @param {?} padding
         * @return {?}
         */
        CssUtils.prototype.calculateWidthWithSize = /**
         * @param {?} size
         * @param {?} padding
         * @return {?}
         */
        function (size, padding) {
            /** @type {?} */
            var paddings = "";
            if (padding) {
                paddings =
                    padding && typeof padding !== "object"
                        ? " - " + spaces[padding] + " - " + spaces[padding]
                        : padding && size
                            ? padding["right"] === undefined && padding["left"]
                                ? " - " + spaces[padding["left"]]
                                : padding["left"] === undefined && padding["right"]
                                    ? " - " + spaces[padding["right"]]
                                    : padding["left"] && padding["right"]
                                        ? " - " + spaces[padding["left"]] + " - " + spaces[padding["right"]]
                                        : ""
                            : "";
            }
            return emotion.css(templateObject_12 || (templateObject_12 = __makeTemplateObject(["\n      width: calc(", " ", ");\n    "], ["\n      width: calc(", " ", ");\n    "])), size, paddings);
        };
        /**
         * @param {?} sizes
         * @param {?} margin
         * @return {?}
         */
        CssUtils.prototype.calculateMinWidth = /**
         * @param {?} sizes
         * @param {?} margin
         * @return {?}
         */
        function (sizes, margin) {
            /** @type {?} */
            var value = margin && typeof margin !== "object"
                ? emotion.css(templateObject_13 || (templateObject_13 = __makeTemplateObject(["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "], ["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "])), sizes["small"], spaces[margin], spaces[margin]) : margin
                ? margin["right"] === undefined && margin["left"]
                    ? emotion.css(templateObject_14 || (templateObject_14 = __makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["left"]]) : margin["left"] === undefined && margin["right"]
                    ? emotion.css(templateObject_15 || (templateObject_15 = __makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["right"]]) : margin["left"] && margin["right"]
                    ? emotion.css(templateObject_16 || (templateObject_16 = __makeTemplateObject(["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "], ["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "])), sizes["small"], spaces[margin["left"]], spaces[margin["right"]]) : emotion.css(templateObject_17 || (templateObject_17 = __makeTemplateObject(["\n              min-width: ", ";\n            "], ["\n              min-width: ", ";\n            "])), sizes["small"])
                : emotion.css(templateObject_18 || (templateObject_18 = __makeTemplateObject(["\n            min-width: ", ";\n          "], ["\n            min-width: ", ";\n          "])), sizes["small"]);
            return value;
        };
        /**
         * @param {?} shadowDepth
         * @return {?}
         */
        CssUtils.prototype.getBoxShadow = /**
         * @param {?} shadowDepth
         * @return {?}
         */
        function (shadowDepth) {
            switch (shadowDepth) {
                case "1":
                    return emotion.css(templateObject_19 || (templateObject_19 = __makeTemplateObject(["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "])));
                case "2":
                    return emotion.css(templateObject_20 || (templateObject_20 = __makeTemplateObject(["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "])));
                default:
                    return emotion.css(templateObject_21 || (templateObject_21 = __makeTemplateObject(["\n          box-shadow: none;\n        "], ["\n          box-shadow: none;\n        "])));
            }
        };
        return CssUtils;
    }());
    var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10, templateObject_11, templateObject_12, templateObject_13, templateObject_14, templateObject_15, templateObject_16, templateObject_17, templateObject_18, templateObject_19, templateObject_20, templateObject_21;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-accordion/dxc-accordion.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcAccordionComponent = /** @class */ (function () {
        function DxcAccordionComponent(cssUtils) {
            this.cssUtils = cssUtils;
            this.disabled = false;
            this.onClick = new core.EventEmitter();
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                margin: null,
                padding: null,
                disabled: false
            });
        }
        Object.defineProperty(DxcAccordionComponent.prototype, "isExpanded", {
            get: /**
             * @return {?}
             */
            function () { return this._isExpanded; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._isExpanded = coercion.coerceBooleanProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DxcAccordionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedIsExpanded = this.isExpanded || false;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcAccordionComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.iconPosition !== 'after') {
                this.iconPosition = 'before';
            }
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.renderedIsExpanded = this.isExpanded;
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcAccordionComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            if (!this.disabled) {
                this.onClick.emit(!this.renderedIsExpanded);
                if (this.isExpanded === undefined || this.isExpanded === null) {
                    this.renderedIsExpanded = !this.renderedIsExpanded;
                }
            }
            this.renderedIsExpanded === true ? this._matExpansionPanel.open() : this._matExpansionPanel.close();
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcAccordionComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$1 || (templateObject_1$1 = __makeTemplateObject(["\n      cursor: ", ";\n      ", "\n      div.mat-expansion-panel-content {\n          div.mat-expansion-panel-body {\n            display: flex;\n            cursor: default;\n            ", "\n      }\n    }\n    "], ["\n      cursor: ", ";\n      ", "\n      div.mat-expansion-panel-content {\n          div.mat-expansion-panel-body {\n            display: flex;\n            cursor: default;\n            ", "\n      }\n    }\n    "])), inputs.disabled ? "not-allowed" : "pointer", this.cssUtils.getMargins(inputs.margin), this.cssUtils.getPaddings(inputs.padding));
        };
        DxcAccordionComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-accordion',
                        template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel #matExpansionPanel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"renderedIsExpanded\">\r\n    <mat-expansion-panel-header (click)=\"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black,#000) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:flex;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{flex-direction:row-reverse;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey,#666)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white,#fff);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000);border:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);border:2px solid var(--lightGrey,#d9d9d9);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}"]
                    }] }
        ];
        /** @nocollapse */
        DxcAccordionComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcAccordionComponent.propDecorators = {
            mode: [{ type: core.Input }],
            label: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            theme: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            isExpanded: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ['class.light',] }],
            isDark: [{ type: core.HostBinding, args: ['class.dark',] }],
            _matExpansionPanel: [{ type: core.ViewChild, args: ['matExpansionPanel', { static: true },] }]
        };
        return DxcAccordionComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcAccordionComponent.prototype.mode;
        /** @type {?} */
        DxcAccordionComponent.prototype.label;
        /** @type {?} */
        DxcAccordionComponent.prototype.iconSrc;
        /** @type {?} */
        DxcAccordionComponent.prototype.iconPosition;
        /** @type {?} */
        DxcAccordionComponent.prototype.assistiveText;
        /** @type {?} */
        DxcAccordionComponent.prototype.disabled;
        /** @type {?} */
        DxcAccordionComponent.prototype.onClick;
        /** @type {?} */
        DxcAccordionComponent.prototype.theme;
        /** @type {?} */
        DxcAccordionComponent.prototype.margin;
        /** @type {?} */
        DxcAccordionComponent.prototype.padding;
        /**
         * @type {?}
         * @private
         */
        DxcAccordionComponent.prototype._isExpanded;
        /** @type {?} */
        DxcAccordionComponent.prototype.className;
        /** @type {?} */
        DxcAccordionComponent.prototype.isLight;
        /** @type {?} */
        DxcAccordionComponent.prototype.isDark;
        /** @type {?} */
        DxcAccordionComponent.prototype._matExpansionPanel;
        /** @type {?} */
        DxcAccordionComponent.prototype.renderedIsExpanded;
        /** @type {?} */
        DxcAccordionComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcAccordionComponent.prototype.cssUtils;
    }
    var templateObject_1$1;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-accordion/dxc-accordion.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcAccordionModule = /** @class */ (function () {
        function DxcAccordionModule() {
        }
        DxcAccordionModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcAccordionComponent],
                        imports: [
                            common.CommonModule,
                            material.MatExpansionModule,
                            material.MatIconModule,
                            animations.BrowserAnimationsModule
                        ],
                        exports: [DxcAccordionComponent]
                    },] }
        ];
        return DxcAccordionModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-alert/dxc-alert.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcAlertComponent = /** @class */ (function () {
        function DxcAlertComponent(utils) {
            this.utils = utils;
            this.type = "info";
            this.mode = "inline";
            this.onClose = new core.EventEmitter();
            this.isCloseVisible = false;
            this.sizes = {
                small: "42px",
                medium: "120px",
                large: "240px",
                fitContent: "unset"
            };
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "inline",
                margin: null,
                type: "info",
                size: "fitContent"
            });
        }
        /**
         * @return {?}
         */
        DxcAlertComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.isCloseVisible = this.onClose.observers.length > 0;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcAlertComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcAlertComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_3$1 || (templateObject_3$1 = __makeTemplateObject(["\n      .container {\n      font-size: 12px;\n      overflow: hidden;\n      box-shadow: 0px 3px 6px #00000012;\n      border-radius: 4px;\n      font-family: \"Open Sans\", sans-serif;\n      z-index: 300;\n      ", "\n      ", "\n      cursor: default;\n      ", "\n      ", "\n      }\n\n    "], ["\n      .container {\n      font-size: 12px;\n      overflow: hidden;\n      box-shadow: 0px 3px 6px #00000012;\n      border-radius: 4px;\n      font-family: \"Open Sans\", sans-serif;\n      z-index: 300;\n      ", "\n      ", "\n      cursor: default;\n      ",
                "\n      ", "\n      }\n\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), inputs.mode && inputs.mode === "modal"
                ? emotion.css(templateObject_1$2 || (templateObject_1$2 = __makeTemplateObject(["\n              justify-content: center;\n              align-items: center;\n            "], ["\n              justify-content: center;\n              align-items: center;\n            "]))) : emotion.css(templateObject_2$1 || (templateObject_2$1 = __makeTemplateObject([""], [""]))), this.setBackgroundColorByAlertType(inputs.type));
        };
        /**
         * @param {?} type
         * @return {?}
         */
        DxcAlertComponent.prototype.setBackgroundColorByAlertType = /**
         * @param {?} type
         * @return {?}
         */
        function (type) {
            switch (type) {
                case "info":
                    return emotion.css(templateObject_4$1 || (templateObject_4$1 = __makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightBlue);
                case "confirm":
                    return emotion.css(templateObject_5$1 || (templateObject_5$1 = __makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightGreen);
                case "warning":
                    return emotion.css(templateObject_6$1 || (templateObject_6$1 = __makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightYellow);
                case "error":
                    return emotion.css(templateObject_7$1 || (templateObject_7$1 = __makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightPink);
                default:
                    return emotion.css(templateObject_8$1 || (templateObject_8$1 = __makeTemplateObject(["\n          background-color: ", ";\n        "], ["\n          background-color: ", ";\n        "])), colors.lightPink);
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcAlertComponent.prototype.onCloseHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClose.emit($event);
        };
        /**
         * @return {?}
         */
        DxcAlertComponent.prototype.ngAfterViewChecked = /**
         * @return {?}
         */
        function () {
            if (this.content &&
                this.content.nativeElement &&
                this.content.nativeElement.children.length > 0) {
                this.content.nativeElement.classList.add("content");
                // this.content.nativeElement.parentElement.setAttribute('style','min-width: 348px; max-width: 590px;min-height: 92px;');
            }
            else {
                // this.content.nativeElement.parentElement.setAttribute('style','min-width: 590px;max-width: 810px;min-height: 48px;');
            }
        };
        DxcAlertComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-alert",
                        template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n          data-testId=\"closeIcon\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host .alert{display:flex}:host .alert.modal{width:100%;height:100%;justify-content:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:flex;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:flex;flex-grow:1;overflow:hidden;align-items:center}:host .container .alertHeader .headerLabel{display:flex;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0;font-weight:700}:host .container .alertHeader .closeIcon{display:flex;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue,#cee0f5)}:host .warningHeader{background-color:var(--lightYellow,#fcf2bd)}:host .errorHeader{background-color:var(--lightPink,#f9cfcf)}:host .confirmHeader{background-color:var(--lightGreen,#dbf1c4)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcAlertComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcAlertComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            type: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            inlineText: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onClose: [{ type: core.Output }],
            content: [{ type: core.ViewChild, args: ["contents", { static: true },] }]
        };
        return DxcAlertComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcAlertComponent.prototype.className;
        /** @type {?} */
        DxcAlertComponent.prototype.type;
        /** @type {?} */
        DxcAlertComponent.prototype.mode;
        /** @type {?} */
        DxcAlertComponent.prototype.inlineText;
        /** @type {?} */
        DxcAlertComponent.prototype.margin;
        /** @type {?} */
        DxcAlertComponent.prototype.size;
        /** @type {?} */
        DxcAlertComponent.prototype.onClose;
        /** @type {?} */
        DxcAlertComponent.prototype.isCloseVisible;
        /** @type {?} */
        DxcAlertComponent.prototype.content;
        /** @type {?} */
        DxcAlertComponent.prototype.sizes;
        /** @type {?} */
        DxcAlertComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcAlertComponent.prototype.utils;
    }
    var templateObject_1$2, templateObject_2$1, templateObject_3$1, templateObject_4$1, templateObject_5$1, templateObject_6$1, templateObject_7$1, templateObject_8$1;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-alert/dxc-alert.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCAlertModule = /** @class */ (function () {
        function DXCAlertModule() {
        }
        DXCAlertModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcAlertComponent],
                        imports: [common.CommonModule, material.MatSnackBarModule],
                        exports: [DxcAlertComponent]
                    },] }
        ];
        return DXCAlertModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-box/dxc-box.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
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
            this.defaultInputs = new rxjs.BehaviorSubject({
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
                return emotion.css(templateObject_1$3 || (templateObject_1$3 = __makeTemplateObject(["width:unset"], ["width:unset"])));
            }
            if (inputs.size !== "fitContent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_2$2 || (templateObject_2$2 = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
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
            return emotion.css(templateObject_3$2 || (templateObject_3$2 = __makeTemplateObject(["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n  \n      ", "\n      ", "\n      ", "\n      ", "\n    "], ["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n  \n      ", "\n      ", "\n      ", "\n      ", "\n    "])), inputs.display, this.utils.getBoxShadow(inputs.shadowDepth), this.utils.getMargins(inputs.margin), this.utils.getPaddings(inputs.padding), this.calculateWidth(inputs));
        };
        DxcBoxComponent.decorators = [
            { type: core.Component, args: [{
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
            className: [{ type: core.HostBinding, args: ["class",] }],
            shadowDepth: [{ type: core.Input }],
            display: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            size: [{ type: core.Input }]
        };
        return DxcBoxComponent;
    }());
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
    var templateObject_1$3, templateObject_2$2, templateObject_3$2;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-box/dxc-box.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcBoxModule = /** @class */ (function () {
        function DxcBoxModule() {
        }
        DxcBoxModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcBoxComponent],
                        imports: [common.CommonModule],
                        exports: [DxcBoxComponent]
                    },] }
        ];
        return DxcBoxModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-button/dxc-button.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcButtonComponent = /** @class */ (function () {
        function DxcButtonComponent(utils) {
            this.utils = utils;
            this.onClick = new core.EventEmitter();
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "basic",
                theme: "light",
                disabled: false,
                disableRipple: false,
                label: null,
                iconSrc: null,
                iconPosition: "before",
                margin: null,
                size: "fitContent"
            });
            this.sizes = {
                small: "42px",
                medium: "120px",
                large: "240px",
                fillParent: "100%",
                fitContent: "unset"
            };
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcButtonComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.iconPosition !== "after") {
                this.iconPosition = "before";
            }
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcButtonComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcButtonComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClick.emit($event);
        };
        /**
         * @param {?} size
         * @return {?}
         */
        DxcButtonComponent.prototype.setPadding = /**
         * @param {?} size
         * @return {?}
         */
        function (size) {
            if (size === "small") {
                return emotion.css(templateObject_1$4 || (templateObject_1$4 = __makeTemplateObject(["\n        padding: 11px;\n        min-width: calc(100% - 22px);\n      "], ["\n        padding: 11px;\n        min-width: calc(100% - 22px);\n      "])));
            }
            return emotion.css(templateObject_2$3 || (templateObject_2$3 = __makeTemplateObject(["\n      padding: 12px 30px;\n      min-width: unset;\n    "], ["\n      padding: 12px 30px;\n      min-width: unset;\n    "])));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcButtonComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_3$3 || (templateObject_3$3 = __makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      vertical-align: middle;\n      ", "\n      button.mat-raised-button,\n      button.mat-button,\n      button.mat-stroked-button,\n      button.mat-flat-button {\n        ", "\n        border-radius: 4px;\n        width: 100%;\n        min-height: 43px;\n        line-height: 19px;\n        font-size: 14px;\n        font-weight: 500;\n        white-space: normal;\n        letter-spacing: 1px;\n        img {\n          height: 15px;\n          width: 15px;\n          z-index: 20;\n        }\n        .mat-ripple-element {\n          transition-duration: 200ms !important;\n          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        span.mat-button-wrapper {\n          text-transform: uppercase;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n\n          & > span {\n            display: block;\n            width: 100%;\n            z-index: 20;\n            white-space: normal;\n            overflow: hidden;\n            text-overflow: ellipsis;\n            text-align: center;\n          }\n          .icon-before {\n            margin-right: 10px;\n          }\n          .icon-after {\n            margin-left: 10px;\n          }\n\n          mat-icon {\n            font-size: 20px;\n            width: auto;\n            height: auto;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          i {\n            font-size: 18px;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          mat-icon:first-child,\n          i:first-child {\n            margin-right: 6px;\n\n            &:last-child {\n              margin-right: 6px;\n              margin-left: 6px;\n            }\n          }\n\n          span + mat-icon,\n          span + i {\n            margin-left: 6px;\n          }\n        }\n\n        &:attr(disabled) {\n          cursor: not-allowed;\n        }\n\n        &:disabled {\n          cursor: not-allowed;\n          opacity: 0.5;\n        }\n      }\n\n      button.mat-stroked-button {\n        padding: 10px 28px;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      vertical-align: middle;\n      ", "\n      button.mat-raised-button,\n      button.mat-button,\n      button.mat-stroked-button,\n      button.mat-flat-button {\n        ", "\n        border-radius: 4px;\n        width: 100%;\n        min-height: 43px;\n        line-height: 19px;\n        font-size: 14px;\n        font-weight: 500;\n        white-space: normal;\n        letter-spacing: 1px;\n        img {\n          height: 15px;\n          width: 15px;\n          z-index: 20;\n        }\n        .mat-ripple-element {\n          transition-duration: 200ms !important;\n          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        span.mat-button-wrapper {\n          text-transform: uppercase;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n\n          & > span {\n            display: block;\n            width: 100%;\n            z-index: 20;\n            white-space: normal;\n            overflow: hidden;\n            text-overflow: ellipsis;\n            text-align: center;\n          }\n          .icon-before {\n            margin-right: 10px;\n          }\n          .icon-after {\n            margin-left: 10px;\n          }\n\n          mat-icon {\n            font-size: 20px;\n            width: auto;\n            height: auto;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          i {\n            font-size: 18px;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          mat-icon:first-child,\n          i:first-child {\n            margin-right: 6px;\n\n            &:last-child {\n              margin-right: 6px;\n              margin-left: 6px;\n            }\n          }\n\n          span + mat-icon,\n          span + i {\n            margin-left: 6px;\n          }\n        }\n\n        &:attr(disabled) {\n          cursor: not-allowed;\n        }\n\n        &:disabled {\n          cursor: not-allowed;\n          opacity: 0.5;\n        }\n      }\n\n      button.mat-stroked-button {\n        padding: 10px 28px;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setPadding(inputs.size));
        };
        DxcButtonComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-button",
                        template: "<button type=\"button\"\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black,#000)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow,#ffed00)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black,#000);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow,#ffed00)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack,#212121);color:var(--yellow,#ffed00)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white,#fff);background:0 0;border-color:var(--white,#fff);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow,#ffed00)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white,#fff)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey,#d9d9d9);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey,#d9d9d9)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey,#666)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcButtonComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcButtonComponent.propDecorators = {
            mode: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            label: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }]
        };
        return DxcButtonComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcButtonComponent.prototype.mode;
        /** @type {?} */
        DxcButtonComponent.prototype.theme;
        /** @type {?} */
        DxcButtonComponent.prototype.disabled;
        /** @type {?} */
        DxcButtonComponent.prototype.disableRipple;
        /** @type {?} */
        DxcButtonComponent.prototype.label;
        /** @type {?} */
        DxcButtonComponent.prototype.iconSrc;
        /** @type {?} */
        DxcButtonComponent.prototype.iconPosition;
        /** @type {?} */
        DxcButtonComponent.prototype.margin;
        /** @type {?} */
        DxcButtonComponent.prototype.size;
        /** @type {?} */
        DxcButtonComponent.prototype.onClick;
        /** @type {?} */
        DxcButtonComponent.prototype.className;
        /** @type {?} */
        DxcButtonComponent.prototype.isLight;
        /** @type {?} */
        DxcButtonComponent.prototype.isDark;
        /** @type {?} */
        DxcButtonComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcButtonComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcButtonComponent.prototype.utils;
    }
    var templateObject_1$4, templateObject_2$3, templateObject_3$3;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-button/dxc-button.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcButtonModule = /** @class */ (function () {
        function DxcButtonModule() {
        }
        DxcButtonModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcButtonComponent],
                        imports: [
                            common.CommonModule,
                            material.MatButtonModule,
                            material.MatIconModule
                        ],
                        exports: [DxcButtonComponent]
                    },] }
        ];
        return DxcButtonModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-card/dxc-card.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcCardComponent = /** @class */ (function () {
        function DxcCardComponent(utils) {
            this.utils = utils;
            this.onClick = new core.EventEmitter();
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                imageSrc: null,
                imagePosition: "before",
                imagePadding: null,
                imageCover: false,
                imageBgColor: "black",
                outlined: false,
                theme: "light",
                margin: null,
                linkHref: null
            });
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcCardComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcCardComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcCardComponent.prototype.ngAfterContentChecked = /**
         * @return {?}
         */
        function () {
            if (this.content &&
                this.content.nativeElement &&
                this.content.nativeElement.children.length > 0) {
                this.content.nativeElement.classList.add("childComponents");
                this.content.nativeElement.parentElement.classList.add("hasChildren");
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcCardComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClick.emit($event);
        };
        /**
         * @param {?} theme
         * @param {?} href
         * @param {?} outlined
         * @return {?}
         */
        DxcCardComponent.prototype.applyTheme = /**
         * @param {?} theme
         * @param {?} href
         * @param {?} outlined
         * @return {?}
         */
        function (theme, href, outlined) {
            if (theme === "dark") {
                return emotion.css(templateObject_1$5 || (templateObject_1$5 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--black, black);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--black, black);\n          color: white;\n          ",
                    "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                    "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                    ? this.utils.getBoxShadow("1")
                    : this.utils.getBoxShadow(0), !outlined
                    ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                    : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
            }
            else if (theme === "medium") {
                return emotion.css(templateObject_2$4 || (templateObject_2$4 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--lightBlack, #212121);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--lightBlack, #212121);\n          color: white;\n          ",
                    "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                    "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                    ? this.utils.getBoxShadow("1")
                    : this.utils.getBoxShadow(0), !outlined
                    ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                    : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
            }
            else {
                return emotion.css(templateObject_3$4 || (templateObject_3$4 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--white, white);\n          color: black;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid black 2px;\n          color: black;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--white, white);\n          color: black;\n          ",
                    "\n        }\n\n        mat-card.outlined {\n          border: solid black 2px;\n          color: black;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                    "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                    ? this.utils.getBoxShadow("1")
                    : this.utils.getBoxShadow(0), !outlined
                    ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                    : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
            }
        };
        /**
         * @param {?} href
         * @return {?}
         */
        DxcCardComponent.prototype.getCursor = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            if (this.onClick.observers.length > 0 || href) {
                return emotion.css(templateObject_4$2 || (templateObject_4$2 = __makeTemplateObject(["\n        cursor: pointer;\n      "], ["\n        cursor: pointer;\n      "])));
            }
            else {
                return emotion.css(templateObject_5$2 || (templateObject_5$2 = __makeTemplateObject([""], [""])));
            }
        };
        /**
         * @param {?} href
         * @return {?}
         */
        DxcCardComponent.prototype.getBorderOnHover = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            if (this.onClick.observers.length > 0 || href) {
                return emotion.css(templateObject_6$2 || (templateObject_6$2 = __makeTemplateObject(["\n        border-color: var(--yellow, #FFED00);\n      "], ["\n        border-color: var(--yellow, #FFED00);\n      "])));
            }
            else {
                return emotion.css(templateObject_7$2 || (templateObject_7$2 = __makeTemplateObject([""], [""])));
            }
        };
        /**
         * @param {?} href
         * @return {?}
         */
        DxcCardComponent.prototype.getShadowDepthOnHover = /**
         * @param {?} href
         * @return {?}
         */
        function (href) {
            if (this.onClick.observers.length > 0 || href) {
                return "2";
            }
            else {
                return "1";
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcCardComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_10$1 || (templateObject_10$1 = __makeTemplateObject(["\n      display: inline-flex;\n      mat-card {\n        ", "\n        ", "\n        font-size: 14px;\n        display: inline-flex;\n        width: 400px;\n        height: 220px;\n        padding: 0px;\n        .content {\n          overflow: hidden;\n          width: 260px;\n        }\n        img {\n          height: 100%;\n          ", "\n          ", ";\n        }\n\n        .imageContainer {\n          display: inline-flex;\n          background-color: ", ";\n          ", "\n          ", "\n        }\n      }\n\n      mat-card.after {\n        flex-direction: row-reverse;\n        align-items: stretch;\n      }\n\n      mat-card.before {\n        flex-direction: row;\n        align-items: stretch;\n      }\n\n      mat-card.above {\n        flex-direction: column;\n        align-items: center;\n      }\n\n      mat-card.below {\n        flex-direction: column-reverse;\n        align-items: center;\n      }\n\n      mat-card.before {\n        .imageContainer {\n          img {\n            border-top-left-radius: 4px;\n            border-bottom-left-radius: 4px;\n          }\n          border-top-left-radius: 4px;\n          border-bottom-left-radius: 4px;\n        }\n      }\n\n      mat-card.after {\n        .imageContainer {\n          img {\n            border-top-right-radius: 4px;\n            border-bottom-right-radius: 4px;\n          }\n          border-top-right-radius: 4px;\n          border-bottom-right-radius: 4px;\n        }\n      }\n\n      ", "\n    "], ["\n      display: inline-flex;\n      mat-card {\n        ", "\n        ", "\n        font-size: 14px;\n        display: inline-flex;\n        width: 400px;\n        height: 220px;\n        padding: 0px;\n        .content {\n          overflow: hidden;\n          width: 260px;\n        }\n        img {\n          height: 100%;\n          ", "\n          ", ";\n        }\n\n        .imageContainer {\n          display: inline-flex;\n          background-color: ", ";\n          ", "\n          ", "\n        }\n      }\n\n      mat-card.after {\n        flex-direction: row-reverse;\n        align-items: stretch;\n      }\n\n      mat-card.before {\n        flex-direction: row;\n        align-items: stretch;\n      }\n\n      mat-card.above {\n        flex-direction: column;\n        align-items: center;\n      }\n\n      mat-card.below {\n        flex-direction: column-reverse;\n        align-items: center;\n      }\n\n      mat-card.before {\n        .imageContainer {\n          img {\n            border-top-left-radius: 4px;\n            border-bottom-left-radius: 4px;\n          }\n          border-top-left-radius: 4px;\n          border-bottom-left-radius: 4px;\n        }\n      }\n\n      mat-card.after {\n        .imageContainer {\n          img {\n            border-top-right-radius: 4px;\n            border-bottom-right-radius: 4px;\n          }\n          border-top-right-radius: 4px;\n          border-bottom-right-radius: 4px;\n        }\n      }\n\n      ", "\n    "])), this.utils.getMargins(inputs.margin), this.getCursor(inputs.linkHref), this.utils.calculateWidthWithSize("140px", inputs.imagePadding), inputs.imageCover ? emotion.css(templateObject_8$2 || (templateObject_8$2 = __makeTemplateObject(["object-fit: cover"], ["object-fit: cover"]))) : emotion.css(templateObject_9$1 || (templateObject_9$1 = __makeTemplateObject(["object-fit: contain"], ["object-fit: contain"]))), inputs.imageBgColor, this.utils.calculateWidthWithSize("140px", inputs.imagePadding), this.utils.getPaddings(inputs.imagePadding), this.applyTheme(inputs.theme, inputs.linkHref, inputs.outlined));
        };
        DxcCardComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-card",
                        template: "<mat-card\r\n  (click)=\"onClickHandler($event)\"\r\n  [ngClass]=\"[\r\n    outlined ? 'outlined' : '',\r\n    imagePosition === 'before'\r\n      ? 'before'\r\n      : imagePosition === 'after'\r\n      ? 'after'\r\n      : 'before'\r\n  ]\"\r\n>\r\n  <div class=\"imageContainer\">\r\n    <img *ngIf=\"imageSrc\" src=\"{{ imageSrc }}\" />\r\n  </div>\r\n  <div class=\"content\" #content>\r\n    <ng-content></ng-content>\r\n  </div>\r\n</mat-card>\r\n",
                        providers: [CssUtils]
                    }] }
        ];
        /** @nocollapse */
        DxcCardComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcCardComponent.propDecorators = {
            imageSrc: [{ type: core.Input }],
            imagePosition: [{ type: core.Input }],
            imagePadding: [{ type: core.Input }],
            imageCover: [{ type: core.Input }],
            imageBgColor: [{ type: core.Input }],
            outlined: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            linkHref: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }],
            content: [{ type: core.ViewChild, args: ["content", { static: false },] }]
        };
        return DxcCardComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcCardComponent.prototype.imageSrc;
        /** @type {?} */
        DxcCardComponent.prototype.imagePosition;
        /** @type {?} */
        DxcCardComponent.prototype.imagePadding;
        /** @type {?} */
        DxcCardComponent.prototype.imageCover;
        /** @type {?} */
        DxcCardComponent.prototype.imageBgColor;
        /** @type {?} */
        DxcCardComponent.prototype.outlined;
        /** @type {?} */
        DxcCardComponent.prototype.theme;
        /** @type {?} */
        DxcCardComponent.prototype.margin;
        /** @type {?} */
        DxcCardComponent.prototype.linkHref;
        /** @type {?} */
        DxcCardComponent.prototype.onClick;
        /** @type {?} */
        DxcCardComponent.prototype.className;
        /** @type {?} */
        DxcCardComponent.prototype.isLight;
        /** @type {?} */
        DxcCardComponent.prototype.isDark;
        /** @type {?} */
        DxcCardComponent.prototype.content;
        /** @type {?} */
        DxcCardComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcCardComponent.prototype.utils;
    }
    var templateObject_1$5, templateObject_2$4, templateObject_3$4, templateObject_4$2, templateObject_5$2, templateObject_6$2, templateObject_7$2, templateObject_8$2, templateObject_9$1, templateObject_10$1;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-card/dxc-card.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcCardModule = /** @class */ (function () {
        function DxcCardModule() {
        }
        DxcCardModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcCardComponent],
                        imports: [
                            common.CommonModule,
                            material.MatCardModule,
                        ],
                        exports: [DxcCardComponent]
                    },] }
        ];
        return DxcCardModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-checkbox/dxc-checkbox.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcCheckboxComponent = /** @class */ (function () {
        function DxcCheckboxComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                value: null,
                theme: "light",
                checked: false,
                disabled: false,
                disableRipple: false,
                required: false,
                label: null,
                name: null,
                id: null,
                labelPosition: "before",
                margin: null,
                size: "fitContent"
            });
            this.sizes = {
                small: "120px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.onChange = new core.EventEmitter();
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcCheckboxComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.renderedChecked = this.checked;
            this.labelPosition === "after" ? "after" : "before";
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcCheckboxComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedChecked = this.checked;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.required === "") {
                this.required = true;
            }
            else if (this.required === "false") {
                this.required = false;
            }
            else if (this.required === "true") {
                this.required = true;
            }
            if (this.disabled === "" || this.disabled === true) {
                this.required = false;
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcCheckboxComponent.prototype.onValueChange = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onChange.emit($event.checked);
            if (this.checked === undefined || this.checked === null) {
                this.renderedChecked = $event.checked;
            }
            else {
                this.renderedChecked = $event.checked;
                $event.source.checked = this.renderedChecked;
                $event.source._checked = this.renderedChecked;
                $event.source._inputElement.nativeElement.checked = this.renderedChecked;
            }
        };
        /**
         * @param {?} margin
         * @param {?} size
         * @return {?}
         */
        DxcCheckboxComponent.prototype.calculateWidth = /**
         * @param {?} margin
         * @param {?} size
         * @return {?}
         */
        function (margin, size) {
            if (size === "fillParent") {
                return emotion.css(templateObject_1$6 || (templateObject_1$6 = __makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), this.sizes[size]);
            }
            return emotion.css(templateObject_2$5 || (templateObject_2$5 = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[size]);
        };
        /**
         * @param {?} labelPosition
         * @return {?}
         */
        DxcCheckboxComponent.prototype.setTextAlign = /**
         * @param {?} labelPosition
         * @return {?}
         */
        function (labelPosition) {
            if (labelPosition === "before") {
                return emotion.css(templateObject_3$5 || (templateObject_3$5 = __makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcCheckboxComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_4$3 || (templateObject_4$3 = __makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,\n      .mat-checkbox-checked.mat-accent .mat-checkbox-background{\n          background: var(--yellow) !important;\n      }\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "], ["\n      ", "\n      ",
                "\n      display: inline-flex;\n      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,\n      .mat-checkbox-checked.mat-accent .mat-checkbox-background{\n          background: var(--yellow) !important;\n      }\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs.margin, inputs.size), this.setTextAlign(inputs.labelPosition));
        };
        DxcCheckboxComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-checkbox",
                        template: "<mat-checkbox\r\n  theme\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  [aria-labelledby]=\"arialabelledby\"\r\n  (change)=\"onValueChange($event)\"\r\n  data-testid=\"dxcCheckbox\"\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                        providers: [CssUtils],
                        styles: ["", ":host.light{display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black,#000)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed,#d0011b);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white,#fff)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey,#666);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed,#ff6161);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey,#666)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white,#fff);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey,#666)!important}"]
                    }] }
        ];
        /** @nocollapse */
        DxcCheckboxComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcCheckboxComponent.propDecorators = {
            value: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            checked: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            id: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            onChange: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }]
        };
        return DxcCheckboxComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcCheckboxComponent.prototype.value;
        /** @type {?} */
        DxcCheckboxComponent.prototype.theme;
        /** @type {?} */
        DxcCheckboxComponent.prototype.checked;
        /** @type {?} */
        DxcCheckboxComponent.prototype.disableRipple;
        /** @type {?} */
        DxcCheckboxComponent.prototype.disabled;
        /** @type {?} */
        DxcCheckboxComponent.prototype.required;
        /** @type {?} */
        DxcCheckboxComponent.prototype.label;
        /** @type {?} */
        DxcCheckboxComponent.prototype.name;
        /** @type {?} */
        DxcCheckboxComponent.prototype.id;
        /** @type {?} */
        DxcCheckboxComponent.prototype.labelPosition;
        /** @type {?} */
        DxcCheckboxComponent.prototype.margin;
        /** @type {?} */
        DxcCheckboxComponent.prototype.size;
        /** @type {?} */
        DxcCheckboxComponent.prototype.arialabelledby;
        /** @type {?} */
        DxcCheckboxComponent.prototype.onChange;
        /** @type {?} */
        DxcCheckboxComponent.prototype.className;
        /** @type {?} */
        DxcCheckboxComponent.prototype.isLight;
        /** @type {?} */
        DxcCheckboxComponent.prototype.isDark;
        /** @type {?} */
        DxcCheckboxComponent.prototype.renderedChecked;
        /** @type {?} */
        DxcCheckboxComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcCheckboxComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcCheckboxComponent.prototype.utils;
    }
    var templateObject_1$6, templateObject_2$5, templateObject_3$5, templateObject_4$3;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-checkbox/dxc-checkbox.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcCheckboxModule = /** @class */ (function () {
        function DxcCheckboxModule() {
        }
        DxcCheckboxModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcCheckboxComponent],
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            material.MatCheckboxModule,
                            ThemeModule
                        ],
                        exports: [DxcCheckboxComponent]
                    },] }
        ];
        return DxcCheckboxModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-date/dxc-date.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var moment = momentImported;
    var DxcDateComponent = /** @class */ (function () {
        function DxcDateComponent(utils, elem) {
            this.utils = utils;
            this.format = 'dd-MM-yyyy';
            this.theme = 'light';
            this.onInputChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
            this.isLight = true;
            this.isDark = false;
            this.isDisabled = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                value: null,
                format: "dd-MM-yyyy",
                label: null,
                theme: "light",
                iconSrc: null,
                name: null,
                disabled: false,
                required: false,
                assistiveText: null,
                invalid: false,
                disableRipple: false,
                margin: null,
                size: "medium"
            });
            this._sizes = ['medium', 'large', 'fillParent'];
            this._isOpenClicked = false;
            this._isCalendarOpened = false;
            this._isSelectingDate = false;
        }
        /**
         * @private
         * @return {?}
         */
        DxcDateComponent.prototype.calculateComponentValues = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            this.size = this.size ? this._sizes.find((/**
             * @param {?} item
             * @return {?}
             */
            function (item) { return item === _this.size; })) : 'medium';
            this.popOverOffsetX = this.size === 'fillParent' ? null : '130';
            this.isDisabled = this.disabled;
            this.format = this.format ? this.format : this.defaultInputs.getValue().format;
            this.renderedValue = this.value;
            this.dateValue = this.getMomentValue(this.renderedValue, this.format);
            // this.calendarIconSrc =  this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
            this.calendarIconSrc = this.theme === 'light' ? "assets/calendar.svg" : "../../assets/calendar_dark.svg";
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.calculateComponentValues();
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this.calendarDynamicStyle = "" + this.getCalendarContentStyle();
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcDateComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.calculateComponentValues();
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this.calendarDynamicStyle = "" + this.getCalendarContentStyle();
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DxcDateComponent.prototype.onInputChangeHandler = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            if (this._isCalendarOpened)
                this.closeCalendar();
            /** @type {?} */
            var _dateValue = this.getMomentValue(value, this.format);
            /** @type {?} */
            var _dateReturn = {
                stringValue: value,
                dateValue: _dateValue.isValid() ? _dateValue.toDate() : null
            };
            this.onInputChange.emit(_dateReturn);
            if (!this.value) {
                this.renderedValue = value;
                this.dateValue = _dateValue;
            }
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DxcDateComponent.prototype.onSelectedChangeHandler = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            /** @type {?} */
            var _stringValue = this.getDateStringValue(value, this.format);
            /** @type {?} */
            var _dateReturn = {
                stringValue: _stringValue,
                dateValue: value.isValid() ? value.toDate() : null
            };
            this.onInputChange.emit(_dateReturn);
            if (!this.value) {
                this.dateValue = value;
                this.renderedValue = _stringValue;
            }
            this.closeCalendar();
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DxcDateComponent.prototype.onBlurHandler = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.onBlur.emit(value);
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.onClickOutsideHandler = /**
         * @return {?}
         */
        function () {
            if (this._isCalendarOpened) {
                if (!this._isOpenClicked && !this._isSelectingDate) {
                    this.closeCalendar();
                }
                else {
                    this._isOpenClicked = false;
                    this._isSelectingDate = false;
                }
            }
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcDateComponent.prototype.openCalendar = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            var _this = this;
            this._dxcCalendar.activeDate = this.dateValue.isValid() ? this.dateValue : moment();
            this._dxcCalendar.currentView = 'month';
            this._dxcTrigger.openPopover();
            this.resetCalendarState(true);
            setTimeout((/**
             * @return {?}
             */
            function () {
                _this._calendarElemRef['_moveFocusOnNextTick'] = true;
            }), 100);
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.closeCalendar = /**
         * @return {?}
         */
        function () {
            this._dxcTrigger.closePopover();
            this.resetCalendarState();
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.onSelectingDateHandler = /**
         * @return {?}
         */
        function () {
            this._isSelectingDate = true;
        };
        /**
         * @private
         * @param {?=} value
         * @return {?}
         */
        DxcDateComponent.prototype.resetCalendarState = /**
         * @private
         * @param {?=} value
         * @return {?}
         */
        function (value) {
            if (value === void 0) { value = false; }
            this._isOpenClicked = this._isCalendarOpened = this._isSelectingDate = value;
        };
        /**
         * @private
         * @param {?} value
         * @param {?} format
         * @return {?}
         */
        DxcDateComponent.prototype.getMomentValue = /**
         * @private
         * @param {?} value
         * @param {?} format
         * @return {?}
         */
        function (value, format) {
            return moment(value, format.toUpperCase(), true);
        };
        /**
         * @private
         * @param {?} value
         * @param {?} format
         * @return {?}
         */
        DxcDateComponent.prototype.getDateStringValue = /**
         * @private
         * @param {?} value
         * @param {?} format
         * @return {?}
         */
        function (value, format) {
            return value.format(format.toUpperCase());
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.getCalendarContentStyle = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_1$7 || (templateObject_1$7 = __makeTemplateObject(["\n      width: 297px;\n      background: white;\n\n      .mat-calendar {\n        width: 100%;\n      }\n      .mat-calendar-content {\n        height: 88%;\n      }\n      .mat-calendar-table {\n        height: 100%;\n      }\n      .mat-calendar-header {\n        color: black;\n        padding: 0px;\n        margin-bottom: 5px;\n        .mat-calendar-controls {\n          margin: 0px;\n        }\n        .mat-calendar-arrow {\n          margin-left: 8px;\n        }\n      }\n      .mat-calendar-table-header th {\n        font-size: 12px;\n      }\n\n      .mat-calendar-period-button {\n        font-size: 16px;\n      }\n      .mat-calendar-body-selected {\n        border-color: var(--black, black);\n        background-color: var(--black, black);\n        color: var(--yellow, yellow);\n        &:hover {\n          background-color: var(--black, black)\n        }\n        &.mat-calendar-body-today {\n          border: none;\n          box-shadow: none;\n        }\n      }\n      mat-month-view .mat-calendar-body-cell-content {\n        width: 28px;\n        height: 28px;\n      }\n      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n        &:not(.mat-calendar-body-selected):hover {\n          background-color: var(--lightGrey, #D9D9D9) !important;\n        }\n        mat-multi-year-view .mat-calendar-body-cell-content,\n        mat-year-view .mat-calendar-body-cell-content {\n          width: 55px;\n          height: 33px;\n        }\n        .mat-calendar-period-button {\n          padding: 0px;\n          height: 34px;\n          width: 94px;\n          &:hover {\n            background: #00000012;\n          }\n        }\n      }\n     "], ["\n      width: 297px;\n      background: white;\n\n      .mat-calendar {\n        width: 100%;\n      }\n      .mat-calendar-content {\n        height: 88%;\n      }\n      .mat-calendar-table {\n        height: 100%;\n      }\n      .mat-calendar-header {\n        color: black;\n        padding: 0px;\n        margin-bottom: 5px;\n        .mat-calendar-controls {\n          margin: 0px;\n        }\n        .mat-calendar-arrow {\n          margin-left: 8px;\n        }\n      }\n      .mat-calendar-table-header th {\n        font-size: 12px;\n      }\n\n      .mat-calendar-period-button {\n        font-size: 16px;\n      }\n      .mat-calendar-body-selected {\n        border-color: var(--black, black);\n        background-color: var(--black, black);\n        color: var(--yellow, yellow);\n        &:hover {\n          background-color: var(--black, black)\n        }\n        &.mat-calendar-body-today {\n          border: none;\n          box-shadow: none;\n        }\n      }\n      mat-month-view .mat-calendar-body-cell-content {\n        width: 28px;\n        height: 28px;\n      }\n      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n        &:not(.mat-calendar-body-selected):hover {\n          background-color: var(--lightGrey, #D9D9D9) !important;\n        }\n        mat-multi-year-view .mat-calendar-body-cell-content,\n        mat-year-view .mat-calendar-body-cell-content {\n          width: 55px;\n          height: 33px;\n        }\n        .mat-calendar-period-button {\n          padding: 0px;\n          height: 34px;\n          width: 94px;\n          &:hover {\n            background: #00000012;\n          }\n        }\n      }\n     "])));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcDateComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_2$6 || (templateObject_2$6 = __makeTemplateObject(["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n    "], ["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n    "])));
        };
        DxcDateComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-date",
                        template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n\t[arialabelledby]=\"arialabelledby\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\"\r\n  [mdeFocusTrapAutoCaptureEnabled]=\"true\" [mdeFocusTrapEnabled]=\"true\"\r\n  [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\" tabindex=\"0\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar tabindex=\"0\"\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n\t\t  <mat-calendar-header>\r\n\t\t\t  <button>TODAY</button>\r\n\t\t\t</mat-calendar-header>\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                        providers: [CssUtils],
                        styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcDateComponent.ctorParameters = function () { return [
            { type: CssUtils },
            { type: core.ElementRef }
        ]; };
        DxcDateComponent.propDecorators = {
            value: [{ type: core.Input }],
            format: [{ type: core.Input }],
            label: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            name: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            onInputChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            isDisabled: [{ type: core.HostBinding, args: ["class.disabled",] }],
            _dxcTrigger: [{ type: core.ViewChild, args: [mde.MdePopoverTrigger, { static: false },] }],
            _dxcCalendar: [{ type: core.ViewChild, args: ['dxcCalendar', { static: false },] }],
            _calendarElemRef: [{ type: core.ViewChild, args: ['dxcCalendar', { static: false },] }]
        };
        return DxcDateComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcDateComponent.prototype.value;
        /** @type {?} */
        DxcDateComponent.prototype.format;
        /** @type {?} */
        DxcDateComponent.prototype.label;
        /** @type {?} */
        DxcDateComponent.prototype.theme;
        /** @type {?} */
        DxcDateComponent.prototype.iconSrc;
        /** @type {?} */
        DxcDateComponent.prototype.name;
        /** @type {?} */
        DxcDateComponent.prototype.disabled;
        /** @type {?} */
        DxcDateComponent.prototype.required;
        /** @type {?} */
        DxcDateComponent.prototype.assistiveText;
        /** @type {?} */
        DxcDateComponent.prototype.invalid;
        /** @type {?} */
        DxcDateComponent.prototype.disableRipple;
        /** @type {?} */
        DxcDateComponent.prototype.margin;
        /** @type {?} */
        DxcDateComponent.prototype.size;
        /** @type {?} */
        DxcDateComponent.prototype.arialabelledby;
        /** @type {?} */
        DxcDateComponent.prototype.onInputChange;
        /** @type {?} */
        DxcDateComponent.prototype.onBlur;
        /** @type {?} */
        DxcDateComponent.prototype.className;
        /** @type {?} */
        DxcDateComponent.prototype.isLight;
        /** @type {?} */
        DxcDateComponent.prototype.isDark;
        /** @type {?} */
        DxcDateComponent.prototype.isDisabled;
        /** @type {?} */
        DxcDateComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcDateComponent.prototype.renderedValue;
        /** @type {?} */
        DxcDateComponent.prototype.dateValue;
        /** @type {?} */
        DxcDateComponent.prototype.calendarIconSrc;
        /** @type {?} */
        DxcDateComponent.prototype.popOverOffsetX;
        /** @type {?} */
        DxcDateComponent.prototype.calendarDynamicStyle;
        /** @type {?} */
        DxcDateComponent.prototype._dxcTrigger;
        /** @type {?} */
        DxcDateComponent.prototype._dxcCalendar;
        /** @type {?} */
        DxcDateComponent.prototype._calendarElemRef;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype._sizes;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype._isOpenClicked;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype._isCalendarOpened;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype._isSelectingDate;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype.utils;
    }
    var templateObject_1$7, templateObject_2$6;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTextInputComponent = /** @class */ (function () {
        function DxcTextInputComponent(fb, utils, ref) {
            this.fb = fb;
            this.utils = utils;
            this.ref = ref;
            this.isLight = true;
            this.isDark = false;
            this.isDisabled = false;
            this.type = 'text';
            this.theme = "light";
            this.disabled = false;
            this.required = false;
            this.invalid = false;
            this.toolTip = '';
            this.toolTipPosition = 'below';
            this.allowDecimalValue = false;
            this.onClickSuffix = new core.EventEmitter();
            this.onClickPrefix = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
            this.loading = new rxjs.BehaviorSubject(false);
            this.renderedValue = "";
            this.options = [];
            this.dxcAutocompleteMenu = this.getAutoCompleteStyle();
            this.selectionStart = 0;
            this.selectionEnd = 0;
            this.clicked = false;
            this.sizes = {
                small: "42px",
                medium: "240px",
                large: "480px",
                fillParent: "100%"
            };
            this.defaultInputs = new rxjs.BehaviorSubject({
                prefix: null,
                suffix: null,
                prefixIconSrc: null,
                suffixIconSrc: null,
                theme: "light",
                disabled: false,
                required: false,
                invalid: false,
                label: null,
                assistiveText: null,
                placeholder: null,
                name: null,
                value: null,
                margin: null,
                size: "medium"
            });
            this.formControl = null;
            this.matcher = new InvalidStateMatcher();
        }
        /**
         * @return {?}
         */
        DxcTextInputComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedValue = this.value;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this.bindAutocompleteOptions();
            this.autocompleteFunction("");
            this.formControl = new forms.FormControl({ value: this.value, disabled: this.disabled });
            // this.form = this.fb.group({
            //   formControl: new FormControl({ value: '', disabled: this.disabled })
            // });
        };
        /**
         * @private
         * @return {?}
         */
        DxcTextInputComponent.prototype.bindAutocompleteOptions = /**
         * @private
         * @return {?}
         */
        function () {
            if (this.autocompleteOptions && Array.isArray(this.autocompleteOptions)) {
                this.options = this.autocompleteOptions;
            }
        };
        /**
         * @return {?}
         */
        DxcTextInputComponent.prototype.ngAfterViewChecked = /**
         * @return {?}
         */
        function () {
            if (this._valueChangeTrack) {
                this._valueChangeTrack = false;
                this.setCursorSelection(this.singleInput);
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcTextInputComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.isDisabled = this.disabled;
            this.renderedValue = this.value;
            this.label = this.label || "";
            this.matcher.setInvalid(this.invalid);
            if (this.formControl !== null) {
                if (this.disabled) {
                    this.formControl.disable();
                }
                else {
                    this.formControl.enable();
                }
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this._valueChangeTrack = true;
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = false;
            if (this.type !== 'number') {
                this.selectionStart = $event.target.selectionStart;
                this.selectionEnd = $event.target.selectionEnd;
            }
            this.onChange.emit($event.target.value);
            // this.autocompleteFunction($event.target.value);
            if (this.type !== 'number') {
                if (this.value === undefined || this.value === null) {
                    this.renderedValue = $event.target.value;
                }
                else {
                    $event.target.value = this.renderedValue;
                }
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onClickOption = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onChange.emit($event);
            if (this.value === undefined || this.value === null) {
                this.renderedValue = $event;
            }
            else {
                this.singleInput.nativeElement.value = this.renderedValue;
            }
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DxcTextInputComponent.prototype.autocompleteFunction = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            var _this = this;
            if (value &&
                value !== undefined &&
                this.autocompleteOptions &&
                Array.isArray(this.autocompleteOptions)) {
                /** @type {?} */
                var inputValue_1 = value.toLowerCase();
                this.options = this.autocompleteOptions.filter((/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) {
                    return option.toLowerCase().includes(inputValue_1);
                }));
            }
            else if (this.autocompleteOptions &&
                typeof this.autocompleteOptions === "function") {
                this.loading.next(true);
                this.autocompleteOptions(value).subscribe((/**
                 * @param {?} autocompleteOptionsList
                 * @return {?}
                 */
                function (autocompleteOptionsList) {
                    _this.options = autocompleteOptionsList;
                    _this.ref.markForCheck();
                    _this.loading.next(false);
                }), (/**
                 * @param {?} err
                 * @return {?}
                 */
                function (err) { return (_this.options = ["Error"]); }));
            }
        };
        /**
         * internal click event handler
         *
         * @param $event
         */
        /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onClickHandle = /**
         * internal click event handler
         *
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.clicked = true;
        };
        /**
         *Executed when input lost the focus
         */
        /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onBlurHandle = /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onBlur.emit(this.renderedValue);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onClickSuffixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickSuffix.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTextInputComponent.prototype.onClickPrefixHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClickPrefix.emit($event);
        };
        /**
         * @private
         * @param {?} input
         * @return {?}
         */
        DxcTextInputComponent.prototype.setCursorSelection = /**
         * @private
         * @param {?} input
         * @return {?}
         */
        function (input) {
            if (!this.clicked && input && this.type !== 'number') {
                input.nativeElement.selectionStart = this.selectionStart;
                input.nativeElement.selectionEnd = this.selectionEnd;
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcTextInputComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_1$8 || (templateObject_1$8 = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcTextInputComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_2$7 || (templateObject_2$7 = __makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
        };
        /**
         * @return {?}
         */
        DxcTextInputComponent.prototype.getAutoCompleteStyle = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_3$6 || (templateObject_3$6 = __makeTemplateObject(["\n      &::-webkit-scrollbar {\n        width: 3px;\n      }\n      &::-webkit-scrollbar-track {\n        background-color: var(--lightGrey, #d9d9d9);\n        border-radius: 3px;\n      }\n      &::-webkit-scrollbar-thumb {\n        background-color: var(--darkGrey, #666666);\n        border-radius: 3px;\n      }\n    "], ["\n      &::-webkit-scrollbar {\n        width: 3px;\n      }\n      &::-webkit-scrollbar-track {\n        background-color: var(--lightGrey, #d9d9d9);\n        border-radius: 3px;\n      }\n      &::-webkit-scrollbar-thumb {\n        background-color: var(--darkGrey, #666666);\n        border-radius: 3px;\n      }\n    "])));
        };
        DxcTextInputComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-input-text",
                        template: "<mat-form-field [class.invalid]=\"invalid\" [class.disabled]=\"disabled\" appearance=\"standard\"><span matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span><img matPrefix (click)=\"onClickPrefixHandler($event)\" [attr.aria-labelledby]=\"arialabelledby\" class=\"prefixElement\" *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\" />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input matInput #dxcSingleInput [value]=\"renderedValue\" *ngIf=\"type === 'number'\" (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\" (click)=\"onClickHandle($event)\" [required]=\"required\" [name]=\"name\" type=\"text\"\r\n    [errorStateMatcher]=\"matcher\" [placeholder]=\"placeholder\" [disabled]=\"disabled\" [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\"\r\n    [matTooltip]=\"toolTip\" step=\"any\" [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\"\r\n    [attr.maxLength]=\"maxLength\" [attr.allowdecimalvalue]=\"allowDecimalValue\" numbersOnly />\r\n  <input matInput #dxcSingleInput [value]=\"renderedValue\" *ngIf=\"type !== 'number'\" (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\" (click)=\"onClickHandle($event)\" [required]=\"required\" [name]=\"name\" [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\" [placeholder]=\"placeholder\" [disabled]=\"disabled\" [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\"\r\n    [matTooltip]=\"toolTip\" step=\"any\" [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\"\r\n    [attr.maxLength]=\"maxLength\" />\r\n  <!-- <span matSuffix tabindex=\"0\" [attr.aria-label]=\"label\"\r\n  (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffix &&\r\n    !suffixIconSrc\">{{ suffix }}</span>\r\n  <img matSuffix tabindex=\"0\" [attr.aria-label]=\"label\" (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\" src=\"{{ suffixIconSrc }}\" /> -->\r\n  <a href=\"javascript:void(0)\" matSuffix tabindex=\"0\" (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\" *ngIf=\"suffix && !suffixIconSrc\"><span>{{ suffix }}</span></a>\r\n    <a\r\n    href=\"javascript:void(0)\" matSuffix tabindex=\"0\" [attr.aria-labelledby]=\"arialabelledby\" class=\"suffixElement\"\r\n    (click)=\"onClickSuffixHandler($event)\" *ngIf=\"suffixIconSrc\"><img src=\"{{ suffixIconSrc }}\" /></a>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option (click)=\"onClickOption(option)\" *ngFor=\"let option of options\" [value]=\"option\">{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        providers: [CssUtils],
                        styles: [":host.dxc-light .mat-form-field.disabled{pointer-events:none}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-hint{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep.mat-focused .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black,#000)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcTextInputComponent.ctorParameters = function () { return [
            { type: forms.FormBuilder },
            { type: CssUtils },
            { type: core.ChangeDetectorRef }
        ]; };
        DxcTextInputComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            isDisabled: [{ type: core.HostBinding, args: ["class.disabled",] }],
            prefix: [{ type: core.Input }],
            suffix: [{ type: core.Input }],
            prefixIconSrc: [{ type: core.Input }],
            suffixIconSrc: [{ type: core.Input }],
            type: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            label: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            name: [{ type: core.Input }],
            value: [{ type: core.Input }],
            placeholder: [{ type: core.Input }],
            autocompleteOptions: [{ type: core.Input }],
            max: [{ type: core.Input }],
            maxLength: [{ type: core.Input }],
            minLength: [{ type: core.Input }],
            min: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            toolTip: [{ type: core.Input, args: ['tooltip',] }],
            toolTipPosition: [{ type: core.Input, args: ['tooltipposition',] }],
            arialabelledby: [{ type: core.Input }],
            allowDecimalValue: [{ type: core.Input }],
            onClickSuffix: [{ type: core.Output }],
            onClickPrefix: [{ type: core.Output }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }],
            singleInput: [{ type: core.ViewChild, args: ["dxcSingleInput", { static: false },] }]
        };
        return DxcTextInputComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTextInputComponent.prototype.className;
        /** @type {?} */
        DxcTextInputComponent.prototype.isLight;
        /** @type {?} */
        DxcTextInputComponent.prototype.isDark;
        /** @type {?} */
        DxcTextInputComponent.prototype.isDisabled;
        /** @type {?} */
        DxcTextInputComponent.prototype.prefix;
        /** @type {?} */
        DxcTextInputComponent.prototype.suffix;
        /** @type {?} */
        DxcTextInputComponent.prototype.prefixIconSrc;
        /** @type {?} */
        DxcTextInputComponent.prototype.suffixIconSrc;
        /** @type {?} */
        DxcTextInputComponent.prototype.type;
        /** @type {?} */
        DxcTextInputComponent.prototype.theme;
        /** @type {?} */
        DxcTextInputComponent.prototype.disabled;
        /** @type {?} */
        DxcTextInputComponent.prototype.required;
        /** @type {?} */
        DxcTextInputComponent.prototype.invalid;
        /** @type {?} */
        DxcTextInputComponent.prototype.label;
        /** @type {?} */
        DxcTextInputComponent.prototype.assistiveText;
        /** @type {?} */
        DxcTextInputComponent.prototype.name;
        /** @type {?} */
        DxcTextInputComponent.prototype.value;
        /** @type {?} */
        DxcTextInputComponent.prototype.placeholder;
        /** @type {?} */
        DxcTextInputComponent.prototype.autocompleteOptions;
        /** @type {?} */
        DxcTextInputComponent.prototype.max;
        /** @type {?} */
        DxcTextInputComponent.prototype.maxLength;
        /** @type {?} */
        DxcTextInputComponent.prototype.minLength;
        /** @type {?} */
        DxcTextInputComponent.prototype.min;
        /** @type {?} */
        DxcTextInputComponent.prototype.margin;
        /** @type {?} */
        DxcTextInputComponent.prototype.size;
        /** @type {?} */
        DxcTextInputComponent.prototype.toolTip;
        /** @type {?} */
        DxcTextInputComponent.prototype.toolTipPosition;
        /** @type {?} */
        DxcTextInputComponent.prototype.arialabelledby;
        /** @type {?} */
        DxcTextInputComponent.prototype.allowDecimalValue;
        /** @type {?} */
        DxcTextInputComponent.prototype.onClickSuffix;
        /** @type {?} */
        DxcTextInputComponent.prototype.onClickPrefix;
        /** @type {?} */
        DxcTextInputComponent.prototype.onChange;
        /** @type {?} */
        DxcTextInputComponent.prototype.onBlur;
        /** @type {?} */
        DxcTextInputComponent.prototype.loading;
        /** @type {?} */
        DxcTextInputComponent.prototype.renderedValue;
        /**
         * @type {?}
         * @private
         */
        DxcTextInputComponent.prototype._valueChangeTrack;
        /** @type {?} */
        DxcTextInputComponent.prototype.options;
        /** @type {?} */
        DxcTextInputComponent.prototype.dxcAutocompleteMenu;
        /** @type {?} */
        DxcTextInputComponent.prototype.singleInput;
        /** @type {?} */
        DxcTextInputComponent.prototype.selectionStart;
        /** @type {?} */
        DxcTextInputComponent.prototype.selectionEnd;
        /** @type {?} */
        DxcTextInputComponent.prototype.clicked;
        /** @type {?} */
        DxcTextInputComponent.prototype.sizes;
        /** @type {?} */
        DxcTextInputComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcTextInputComponent.prototype.formControl;
        /** @type {?} */
        DxcTextInputComponent.prototype.matcher;
        /** @type {?} */
        DxcTextInputComponent.prototype.form;
        /**
         * @type {?}
         * @private
         */
        DxcTextInputComponent.prototype.fb;
        /**
         * @type {?}
         * @private
         */
        DxcTextInputComponent.prototype.utils;
        /**
         * @type {?}
         * @private
         */
        DxcTextInputComponent.prototype.ref;
    }
    /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    var /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    InvalidStateMatcher = /** @class */ (function () {
        function InvalidStateMatcher() {
        }
        /**
         * @return {?}
         */
        InvalidStateMatcher.prototype.isErrorState = /**
         * @return {?}
         */
        function () {
            return this.invalid;
        };
        /**
         * @param {?} invalid
         * @return {?}
         */
        InvalidStateMatcher.prototype.setInvalid = /**
         * @param {?} invalid
         * @return {?}
         */
        function (invalid) {
            this.invalid = invalid;
        };
        return InvalidStateMatcher;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        InvalidStateMatcher.prototype.invalid;
    }
    var templateObject_1$8, templateObject_2$7, templateObject_3$6;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-text-input/number-only.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var NumberDirective = /** @class */ (function () {
        function NumberDirective(_el) {
            this._el = _el;
        }
        /**
         * @param {?} event
         * @return {?}
         */
        NumberDirective.prototype.onInputChange = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            /** @type {?} */
            var initalValue = this._el.nativeElement.value;
            /** @type {?} */
            var isAllowDecimal = this._el.nativeElement.getAttribute('allowdecimalvalue');
            isAllowDecimal = (isAllowDecimal === 'true');
            if (isAllowDecimal !== null && !isAllowDecimal) {
                this._el.nativeElement.value = initalValue.replace(/[^0-9]*/g, '');
            }
            else {
                this._el.nativeElement.value = initalValue.replace(/[^0-9\.]/g, '');
            }
            if (initalValue !== this._el.nativeElement.value) {
                event.stopPropagation();
            }
        };
        NumberDirective.decorators = [
            { type: core.Directive, args: [{
                        selector: 'input[numbersOnly]'
                    },] }
        ];
        /** @nocollapse */
        NumberDirective.ctorParameters = function () { return [
            { type: core.ElementRef }
        ]; };
        NumberDirective.propDecorators = {
            onInputChange: [{ type: core.HostListener, args: ['input', ['$event'],] }]
        };
        return NumberDirective;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        NumberDirective.prototype._el;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-text-input/dxc-input-text.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCInputTextModule = /** @class */ (function () {
        function DXCInputTextModule() {
        }
        DXCInputTextModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcTextInputComponent,
                            NumberDirective
                        ],
                        imports: [
                            common.CommonModule,
                            forms.ReactiveFormsModule,
                            material.MatInputModule,
                            material.MatTooltipModule,
                            material.MatFormFieldModule,
                            forms.FormsModule,
                            material.MatAutocompleteModule
                        ],
                        exports: [DxcTextInputComponent]
                    },] }
        ];
        return DXCInputTextModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-date/dxc-date.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ɵ0 = materialMomentAdapter.MAT_MOMENT_DATE_FORMATS;
    var DxcDateModule = /** @class */ (function () {
        function DxcDateModule() {
        }
        DxcDateModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            DxcDateComponent
                        ],
                        imports: [
                            common.CommonModule,
                            material.MatDatepickerModule,
                            materialMomentAdapter.MatMomentDateModule,
                            forms.FormsModule,
                            DXCInputTextModule,
                            DxcBoxModule,
                            ThemeModule,
                            mde.MdePopoverModule,
                            ngClickOutside.ClickOutsideModule
                        ],
                        providers: [
                            { provide: material.DateAdapter, useClass: materialMomentAdapter.MomentDateAdapter, deps: [material.MAT_DATE_LOCALE] },
                            { provide: material.MAT_DATE_FORMATS, useValue: ɵ0 }
                        ],
                        exports: [
                            DxcDateComponent
                        ]
                    },] }
        ];
        return DxcDateModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-dialog/dxc-dialog.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcDialogComponent = /** @class */ (function () {
        function DxcDialogComponent(utils) {
            var _this = this;
            this.utils = utils;
            this.overlay = true;
            this.isCloseVisible = true;
            this.closeTitle = 'Close';
            this.minimizeTitle = 'Minimize';
            this.maximizeTitle = 'Maximize';
            this.onCloseClick = new core.EventEmitter();
            this.onBackgroundClick = new core.EventEmitter();
            this.isMinimize = false;
            this.cdkDragDisabled = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                overlay: true,
                isCloseVisible: true,
                padding: null,
                dragtop: '350px',
                dragleft: '200px'
            });
            this.cdkDragEnded = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                /** @type {?} */
                var element = event.source.getRootElement();
                /** @type {?} */
                var coordinate = element.getBoundingClientRect();
                /** @type {?} */
                var inputs = { dragtop: (300 + (coordinate.y)) + 'px', dragleft: (110 + (coordinate.x) + 'px') };
                _this.defaultInputs.next(__assign({}, _this.defaultInputs.getValue(), inputs));
                _this.className = "" + _this.getDynamicStyle(_this.defaultInputs.getValue());
            });
        }
        ;
        /**
         * @return {?}
         */
        DxcDialogComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcDialogComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcDialogComponent.prototype.onCloseHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onCloseClick.emit($event);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcDialogComponent.prototype.onMinimizeHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.isMinimize = true;
            this.cdkDragDisabled = true;
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcDialogComponent.prototype.onMaxmimizeHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.isMinimize = false;
            this.cdkDragDisabled = false;
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcDialogComponent.prototype.onBackgroundClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onBackgroundClick.emit($event);
        };
        /**
         * @private
         * @param {?} overlay
         * @return {?}
         */
        DxcDialogComponent.prototype.overlayStyle = /**
         * @private
         * @param {?} overlay
         * @return {?}
         */
        function (overlay) {
            if (overlay === true) {
                return emotion.css(templateObject_1$9 || (templateObject_1$9 = __makeTemplateObject(["\n        background-color: rgba(0, 0, 0, 0.7);\n      "], ["\n        background-color: rgba(0, 0, 0, 0.7);\n      "])));
            }
            else
                return emotion.css(templateObject_2$8 || (templateObject_2$8 = __makeTemplateObject(["\n        background-color: transparent;\n      "], ["\n        background-color: transparent;\n      "])));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcDialogComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_5$3 || (templateObject_5$3 = __makeTemplateObject(["\n    .minimizedialog{\n      position: absolute !important;\n      left: calc(100vw - ", ");\n      top: calc(100vh - ", ");\n      width: 12% !important;\n      z-index: 99999;\n    }\n    .dialog {\n        position: fixed;\n        z-index: 200;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .miniIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 32px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .maxIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 6px;\n              right: 6px;\n              svg {\n                cursor: pointer;\n                width: 28px;\n                height: 26px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n    .minimizedialog{\n      position: absolute !important;\n      left: calc(100vw - ", ");\n      top: calc(100vh - ", ");\n      width: 12% !important;\n      z-index: 99999;\n    }\n    .dialog {\n        position: fixed;\n        z-index: 200;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white, white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 7px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .miniIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 4px;\n              right: 32px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .maxIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 6px;\n              right: 6px;\n              svg {\n                cursor: pointer;\n                width: 28px;\n                height: 26px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey, #D9D9D9);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey, #666666);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), inputs.dragleft, inputs.dragtop, this.overlayStyle(inputs.overlay), inputs.isCloseVisible ? emotion.css(templateObject_3$7 || (templateObject_3$7 = __makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : emotion.css(templateObject_4$4 || (templateObject_4$4 = __makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
        };
        DxcDialogComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-dialog",
                        template: "<div class=\"dialog\">\r\n  <div class=\"backOverlay\" role=\"overlay\" (click)=\"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\">\r\n  </div>\r\n  <div class=\"container\" mat-dialog-title>\r\n    <div class=\"dialogContainer\">\r\n      <span *ngIf=\"false\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"minimizeTitle\" class=\"miniIcon\"\r\n        [matTooltip]=\"minimizeTitle\" (click)=\"onMinimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0V0z\" fill=\"none\" />\r\n          <path d=\"M6 19h12v2H6z\" /></svg>\r\n      </span>\r\n      <span *ngIf=\"false\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"maximizeTitle\" class=\"maxIcon\"\r\n        [matTooltip]=\"maximizeTitle\" (click)=\"onMaxmimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          <path\r\n            d=\"M19 19H5V5h7V3H5c-1.11 0-2 .9-2 2v14c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2v-7h-2v7zM14 3v2h3.59l-9.83 9.83 1.41 1.41L19 6.41V10h2V3h-7z\" />\r\n          </svg>\r\n      </span>\r\n      <span role=\"link\" tabindex=\"0\" [attr.aria-label]=\"closeTitle\" class=\"closeIcon\" [matTooltip]=\"closeTitle\"\r\n        *ngIf=\"isCloseVisible\" (click)=\"onCloseHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\">\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\" />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n\r\n      <div class=\"content\" [hidden]=\"isMinimize\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                        providers: [CssUtils]
                    }] }
        ];
        /** @nocollapse */
        DxcDialogComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcDialogComponent.propDecorators = {
            overlay: [{ type: core.Input }],
            isCloseVisible: [{ type: core.Input }],
            closeTitle: [{ type: core.Input }],
            minimizeTitle: [{ type: core.Input }],
            maximizeTitle: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            onCloseClick: [{ type: core.Output }],
            onBackgroundClick: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }]
        };
        return DxcDialogComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcDialogComponent.prototype.overlay;
        /** @type {?} */
        DxcDialogComponent.prototype.isCloseVisible;
        /** @type {?} */
        DxcDialogComponent.prototype.closeTitle;
        /** @type {?} */
        DxcDialogComponent.prototype.minimizeTitle;
        /** @type {?} */
        DxcDialogComponent.prototype.maximizeTitle;
        /** @type {?} */
        DxcDialogComponent.prototype.padding;
        /** @type {?} */
        DxcDialogComponent.prototype.onCloseClick;
        /** @type {?} */
        DxcDialogComponent.prototype.onBackgroundClick;
        /** @type {?} */
        DxcDialogComponent.prototype.className;
        /** @type {?} */
        DxcDialogComponent.prototype.isMinimize;
        /** @type {?} */
        DxcDialogComponent.prototype.cdkDragDisabled;
        /** @type {?} */
        DxcDialogComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcDialogComponent.prototype.cdkDragEnded;
        /**
         * @type {?}
         * @private
         */
        DxcDialogComponent.prototype.utils;
        /* Skipping unhandled member: ;*/
    }
    var templateObject_1$9, templateObject_2$8, templateObject_3$7, templateObject_4$4, templateObject_5$3;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-dialog/dxc-dialog.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCDialogModule = /** @class */ (function () {
        function DXCDialogModule() {
        }
        DXCDialogModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcDialogComponent],
                        imports: [
                            common.CommonModule,
                            material.MatTooltipModule,
                            dragDrop.DragDropModule
                        ],
                        exports: [DxcDialogComponent]
                    },] }
        ];
        return DXCDialogModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-dropdown/dxc-dropdown.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcDropdownComponent = /** @class */ (function () {
        function DxcDropdownComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.theme = "light";
            this.disableRipple = false;
            this.iconPosition = "before";
            this.optionsIconPosition = "before";
            this.mode = "basic";
            this.showCaret = true;
            this.label = "";
            this.onSelectOption = new core.EventEmitter();
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                options: null,
                disableRipple: false,
                name: null,
                iconPosition: "before",
                optionsIconPosition: "before",
                mode: "basic",
                showCaret: true,
                iconSrc: null,
                label: null,
                margin: null,
                size: "fitContent"
            });
            this.arrowClass = "down";
            this.menuOpened = "closed";
            this.width = "";
            this.sizes = {
                small: "60px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
        }
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.ngAfterViewChecked = /**
         * @return {?}
         */
        function () {
            if (this.dropdownButton &&
                this.dropdownButton._elementRef &&
                this.dropdownButton._elementRef.nativeElement &&
                this.dropdownButton._elementRef.nativeElement.offsetWidth) {
                this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
                this.menuOptions = "" + this.setDxcMenuOptionsStyle(this.defaultInputs.getValue());
                this.menuOptions = "" + this.setWidth();
            }
        };
        /**
         * @param {?} theme
         * @return {?}
         */
        DxcDropdownComponent.prototype.getStylesForTheme = /**
         * @param {?} theme
         * @return {?}
         */
        function (theme) {
            if (theme === "light") {
                return this.getStylesForLightTheme();
            }
            else {
                return this.getStylesForDarkTheme();
            }
        };
        /**
         * @param {?} theme
         * @param {?} mode
         * @return {?}
         */
        DxcDropdownComponent.prototype.getBackgroundColorBaseOnModeAndTheme = /**
         * @param {?} theme
         * @param {?} mode
         * @return {?}
         */
        function (theme, mode) {
            /** @type {?} */
            var backgroundColor = "";
            /** @type {?} */
            var borderColor = "";
            /** @type {?} */
            var color = "";
            if (theme === "light" && mode === "outlined") {
                backgroundColor = "var(--white, white)";
                borderColor = "var(--black, black)";
                color = "var(--black, black)";
            }
            else if (theme === "light" && mode === "basic") {
                backgroundColor = "var(--black, black)";
                borderColor = "var(--white, white)";
                color = "var(--white, white)";
            }
            else if (theme === "dark" && mode === "outlined") {
                backgroundColor = "var(--black, black)";
                borderColor = "var(--white, white)";
                color = "var(--white, white)";
            }
            else if (theme === "dark" && mode === "basic") {
                backgroundColor = "var(--white, white)";
                borderColor = "var(--white, white)";
                color = "var(--black, black)";
            }
            else {
                backgroundColor = "var(--white, white)";
                borderColor = "var(--black, black)";
                color = "var(--black, black)";
            }
            return emotion.css(templateObject_1$a || (templateObject_1$a = __makeTemplateObject(["\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n        background-color: ", ";\n        border-color: ", ";\n      }\n    "], ["\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n        background-color: ", ";\n        border-color: ", ";\n      }\n    "])), mode === "outlined" ? "-2px" : "2px", color, backgroundColor, borderColor);
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.getStylesForDarkTheme = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_2$9 || (templateObject_2$9 = __makeTemplateObject(["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite, #EEEEEE);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey, #666666);\n        }\n      }\n    "], ["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite, #EEEEEE);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey, #666666);\n        }\n      }\n    "])), this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode));
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.getStylesForLightTheme = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_3$8 || (templateObject_3$8 = __makeTemplateObject(["\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite, #EEEEEE);\n          color: var(--black, black);\n        }\n        &:active {\n          background: var(--lightGrey, #D9D9D9);\n        }\n      }\n      &.basic {\n        background-color: var(--black, black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white, white);\n            &:hover {\n              background: var(--darkWhite, #EEEEEE);\n              color: var(--black, black);\n            }\n            &:active {\n              background: var(--lightGrey, #D9D9D9);\n              color: var(--black, black);\n            }\n          }\n        }\n      }\n    "], ["\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite, #EEEEEE);\n          color: var(--black, black);\n        }\n        &:active {\n          background: var(--lightGrey, #D9D9D9);\n        }\n      }\n      &.basic {\n        background-color: var(--black, black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white, white);\n            &:hover {\n              background: var(--darkWhite, #EEEEEE);\n              color: var(--black, black);\n            }\n            &:active {\n              background: var(--lightGrey, #D9D9D9);\n              color: var(--black, black);\n            }\n          }\n        }\n      }\n    "])), this.width, this.mode === 'outlined' ? '2px solid' : 'none', this.getBackgroundColorBaseOnModeAndTheme("light", this.mode));
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.setWidth = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_4$5 || (templateObject_4$5 = __makeTemplateObject(["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width:", "px;\n\n      }\n    "], ["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width:", "px;\n\n      }\n    "])), this.getStylesForTheme(this.theme), this.width);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcDropdownComponent.prototype.setDxcMenuOptionsStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_5$4 || (templateObject_5$4 = __makeTemplateObject(["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "], ["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "])), this.mode === "outlined" ? "2px solid" : "transparent", this.theme === "dark" ? "white" : "black", this.getStylesForTheme(this.theme), this.width, this.width, this.calculateWidth(inputs), this.sizes[inputs.size]);
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcDropdownComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            if (this.dropdownButton &&
                this.dropdownButton._elementRef &&
                this.dropdownButton._elementRef.nativeElement &&
                this.dropdownButton._elementRef.nativeElement.offsetWidth) {
                this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            }
            this.hasOptionsOnlyIcons();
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.isMenuOpened = /**
         * @return {?}
         */
        function () {
            this.arrowClass = this.arrowClass === "down" ? "up" : "down";
            this.menuOpened = this.menuOpened === "opened" ? "closed" : "opened";
        };
        /**
         * @param {?} option
         * @return {?}
         */
        DxcDropdownComponent.prototype.selectedOption = /**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            this.onSelectOption.emit(option.value);
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.hasOptionsOnlyIcons = /**
         * @return {?}
         */
        function () {
            if (this.options) {
                this.onlyHasIcons = this.options.every((/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) { return option.iconSrc && !option.label; }));
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcDropdownComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === undefined || inputs.size === null) {
                return emotion.css(templateObject_6$3 || (templateObject_6$3 = __makeTemplateObject(["\n        width: unset;\n      "], ["\n        width: unset;\n      "])));
            }
            if (inputs.size !== "fitContent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_7$3 || (templateObject_7$3 = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcDropdownComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_8$3 || (templateObject_8$3 = __makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        align-items: center;\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        align-items: center;\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.calculateWidth(inputs), this.calculateWidth(inputs));
        };
        DxcDropdownComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-dropdown",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        template: "<button\r\n  #dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\">\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \">\r\n\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\">\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                        providers: [CssUtils],
                        styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:flex;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;flex-direction:row-reverse;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white,#fff) 0 0 no-repeat padding-box;border:2px solid var(--black,#000)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite,#eee)}:host.dxc-light .menu-buttom-label{color:var(--black,#000)}:host.dxc-light .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black,#000)}:host.dxc-light button.mat-button.basic{background-color:var(--black,#000);color:var(--white,#fff);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white,#fff)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite,#eee);color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey,#d9d9d9);color:var(--black,#000)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcDropdownComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcDropdownComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            theme: [{ type: core.Input }],
            options: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            name: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            optionsIconPosition: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            showCaret: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            label: [{ type: core.Input }],
            onSelectOption: [{ type: core.Output }],
            dropdownButton: [{ type: core.ViewChild, args: ["dropdownButton", { static: true },] }]
        };
        return DxcDropdownComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcDropdownComponent.prototype.className;
        /** @type {?} */
        DxcDropdownComponent.prototype.isLight;
        /** @type {?} */
        DxcDropdownComponent.prototype.isDark;
        /** @type {?} */
        DxcDropdownComponent.prototype.theme;
        /** @type {?} */
        DxcDropdownComponent.prototype.options;
        /** @type {?} */
        DxcDropdownComponent.prototype.disableRipple;
        /** @type {?} */
        DxcDropdownComponent.prototype.name;
        /** @type {?} */
        DxcDropdownComponent.prototype.iconPosition;
        /** @type {?} */
        DxcDropdownComponent.prototype.optionsIconPosition;
        /** @type {?} */
        DxcDropdownComponent.prototype.mode;
        /** @type {?} */
        DxcDropdownComponent.prototype.margin;
        /** @type {?} */
        DxcDropdownComponent.prototype.size;
        /** @type {?} */
        DxcDropdownComponent.prototype.showCaret;
        /** @type {?} */
        DxcDropdownComponent.prototype.iconSrc;
        /** @type {?} */
        DxcDropdownComponent.prototype.label;
        /** @type {?} */
        DxcDropdownComponent.prototype.onSelectOption;
        /** @type {?} */
        DxcDropdownComponent.prototype.dropdownButton;
        /** @type {?} */
        DxcDropdownComponent.prototype.menuOptions;
        /** @type {?} */
        DxcDropdownComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcDropdownComponent.prototype.onlyHasIcons;
        /** @type {?} */
        DxcDropdownComponent.prototype.arrowClass;
        /** @type {?} */
        DxcDropdownComponent.prototype.menuOpened;
        /**
         * @type {?}
         * @private
         */
        DxcDropdownComponent.prototype.width;
        /** @type {?} */
        DxcDropdownComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcDropdownComponent.prototype.utils;
    }
    var templateObject_1$a, templateObject_2$9, templateObject_3$8, templateObject_4$5, templateObject_5$4, templateObject_6$3, templateObject_7$3, templateObject_8$3;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-dropdown/dxc-dropdown.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCDropdownModule = /** @class */ (function () {
        function DXCDropdownModule() {
        }
        DXCDropdownModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcDropdownComponent],
                        imports: [
                            common.CommonModule,
                            material.MatMenuModule,
                            material.MatButtonModule
                        ],
                        exports: [DxcDropdownComponent]
                    },] }
        ];
        return DXCDropdownModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-footer/dxc-footer.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcFooterComponent = /** @class */ (function () {
        function DxcFooterComponent(utils) {
            this.utils = utils;
            this.defaultInputs = new rxjs.BehaviorSubject({
                socialLinks: {},
                bottomLinks: {},
                copyright: "",
                logoSrc: null,
                margin: null,
                padding: null
            });
            this.footerHeaderStyle = emotion.css(templateObject_1$b || (templateObject_1$b = __makeTemplateObject(["\n    display: flex;\n    justify-content: space-between;\n  "], ["\n    display: flex;\n    justify-content: space-between;\n  "])));
            this.socialIconsStyle = emotion.css(templateObject_2$a || (templateObject_2$a = __makeTemplateObject(["\n    display: flex;\n    align-items: center;\n  "], ["\n    display: flex;\n    align-items: center;\n  "])));
            this.socialIconStyle = emotion.css(templateObject_3$9 || (templateObject_3$9 = __makeTemplateObject(["\n    display: inline-flex;\n  "], ["\n    display: inline-flex;\n  "])));
            this.socialIconImageStyle = emotion.css(templateObject_4$6 || (templateObject_4$6 = __makeTemplateObject(["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "], ["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "])));
            this.socialLinksStyle = emotion.css(templateObject_5$5 || (templateObject_5$5 = __makeTemplateObject(["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "], ["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "])));
            this.bottomLinkStyle = emotion.css(templateObject_6$4 || (templateObject_6$4 = __makeTemplateObject(["\n    text-decoration: none;\n    color: var(--white, white);\n    font-size: 12px;\n  "], ["\n    text-decoration: none;\n    color: var(--white, white);\n    font-size: 12px;\n  "])));
        }
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFooterComponent.prototype.onResize = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.innerWidth = event.target.innerWidth;
            if (this.innerWidth <= responsiveSizes.tablet) {
                this.isResponsive = true;
            }
            else {
                this.isResponsive = false;
            }
            this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
        };
        /**
         * @return {?}
         */
        DxcFooterComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.innerWidth = window.innerWidth;
            this.childComponentsStyle = "" + this.setChildComponentsStyle(this.defaultInputs.getValue());
            if (this.innerWidth <= responsiveSizes.tablet) {
                this.isResponsive = true;
            }
            else {
                this.isResponsive = false;
            }
            this.footerContainerStyle = "" + this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive);
            this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
            this.bottomLinksLength = this.bottomLinks.length - 1;
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcFooterComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.footerContainerStyle = "" + this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive);
            this.childComponentsStyle = "" + this.setChildComponentsStyle(this.defaultInputs.getValue());
            this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
            this.bottomLinksLength = this.bottomLinks.length - 1;
        };
        /**
         * @return {?}
         */
        DxcFooterComponent.prototype.getLogoDxc = /**
         * @return {?}
         */
        function () {
            return "../../assets/dxc_logo_wht.png";
        };
        /**
         * @param {?} input
         * @param {?} responsive
         * @return {?}
         */
        DxcFooterComponent.prototype.setFooterContainerStyle = /**
         * @param {?} input
         * @param {?} responsive
         * @return {?}
         */
        function (input, responsive) {
            return emotion.css(templateObject_7$4 || (templateObject_7$4 = __makeTemplateObject(["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black, black);\n      ", "\n    "], ["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black, black);\n      ", "\n    "])), responsive ? "20px" : "20px 60px 20px 20px", this.utils.getTopMargin(input.margin));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcFooterComponent.prototype.setChildComponentsStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_8$4 || (templateObject_8$4 = __makeTemplateObject(["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "], ["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "])), this.utils.getPaddings(inputs.padding));
        };
        /**
         * @param {?} responsive
         * @return {?}
         */
        DxcFooterComponent.prototype.setFooterFooterStyle = /**
         * @param {?} responsive
         * @return {?}
         */
        function (responsive) {
            return emotion.css(templateObject_9$2 || (templateObject_9$2 = __makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white, white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow, #FFED00);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white, white);\n          font-size: 12px;\n        }\n      }\n    "], ["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white, white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow, #FFED00);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white, white);\n          font-size: 12px;\n        }\n      }\n    "])), responsive ? "column" : "row", responsive ? "center" : "flex-end", responsive ? "100%" : "40%", responsive ? "100%" : "40%", responsive ? "center" : "right", responsive ? "100%" : "60%", responsive ? "100%" : "60%", responsive ? "center" : "", responsive ? "40px 0 40px 0" : "");
        };
        DxcFooterComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-footer",
                        template: "<div [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [".defaultImgLogo{content:url(../../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
                    }] }
        ];
        /** @nocollapse */
        DxcFooterComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcFooterComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            socialLinks: [{ type: core.Input }],
            bottomLinks: [{ type: core.Input }],
            copyright: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            logoSrc: [{ type: core.Input }],
            onResize: [{ type: core.HostListener, args: ["window:resize", ["$event"],] }]
        };
        return DxcFooterComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcFooterComponent.prototype.className;
        /** @type {?} */
        DxcFooterComponent.prototype.socialLinks;
        /** @type {?} */
        DxcFooterComponent.prototype.bottomLinks;
        /** @type {?} */
        DxcFooterComponent.prototype.copyright;
        /** @type {?} */
        DxcFooterComponent.prototype.margin;
        /** @type {?} */
        DxcFooterComponent.prototype.padding;
        /** @type {?} */
        DxcFooterComponent.prototype.logoSrc;
        /** @type {?} */
        DxcFooterComponent.prototype.defaultImglogo;
        /** @type {?} */
        DxcFooterComponent.prototype.innerWidth;
        /** @type {?} */
        DxcFooterComponent.prototype.isResponsive;
        /** @type {?} */
        DxcFooterComponent.prototype.bottomLinksLength;
        /** @type {?} */
        DxcFooterComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcFooterComponent.prototype.footerContainerStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.footerHeaderStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.socialIconsStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.socialIconStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.socialIconImageStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.childComponentsStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.footerFooterStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.socialLinksStyle;
        /** @type {?} */
        DxcFooterComponent.prototype.bottomLinkStyle;
        /**
         * @type {?}
         * @private
         */
        DxcFooterComponent.prototype.utils;
    }
    var templateObject_1$b, templateObject_2$a, templateObject_3$9, templateObject_4$6, templateObject_5$5, templateObject_6$4, templateObject_7$4, templateObject_8$4, templateObject_9$2;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-footer/dxc-footer.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCFooterModule = /** @class */ (function () {
        function DXCFooterModule() {
        }
        DXCFooterModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcFooterComponent],
                        imports: [common.CommonModule, material.MatToolbarModule],
                        exports: [DxcFooterComponent]
                    },] }
        ];
        return DXCFooterModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-header/dxc-header.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcHeaderComponent = /** @class */ (function () {
        function DxcHeaderComponent(utils) {
            this.utils = utils;
            this.theme = "light";
            this.onClick = new core.EventEmitter();
            this.isResponsive = false;
            this.isMenuVisible = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                underline: false,
                logoSrc: null,
                margin: null,
                padding: null,
                isResponsive: false,
                isMenuVisible: false,
                innerWidth: innerWidth
            });
        }
        /**
         * @param {?} event
         * @return {?}
         */
        DxcHeaderComponent.prototype.onResize = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.innerWidth = event.target.innerWidth;
            if (this.innerWidth <= responsiveSizes.tablet) {
                this.isResponsive = true;
            }
            else {
                this.isResponsive = false;
            }
            this.updateCss();
        };
        /**
         * @return {?}
         */
        DxcHeaderComponent.prototype.updateCss = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(__assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }));
            this.responsiveMenu = "" + this.getResponsiveMenuStyle(__assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }));
        };
        /**
         * @return {?}
         */
        DxcHeaderComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.innerWidth = window.innerWidth;
            if (this.innerWidth <= responsiveSizes.tablet && !this.isResponsive) {
                this.isResponsive = true;
            }
            else {
                this.isResponsive = false;
            }
            this.updateCss();
        };
        /**
         * @return {?}
         */
        DxcHeaderComponent.prototype.showMenu = /**
         * @return {?}
         */
        function () {
            this.isMenuVisible = !this.isMenuVisible;
            this.updateCss();
        };
        /**
         * @param {?} margin
         * @return {?}
         */
        DxcHeaderComponent.prototype.getBottomMargin = /**
         * @param {?} margin
         * @return {?}
         */
        function (margin) {
            return margin && typeof margin !== "object"
                ? emotion.css(templateObject_1$c || (templateObject_1$c = __makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_2$b || (templateObject_2$b = __makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin["bottom"]]) : emotion.css(templateObject_3$a || (templateObject_3$a = __makeTemplateObject(["\n          margin-bottom: 0px;\n        "], ["\n          margin-bottom: 0px;\n        "])));
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcHeaderComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.updateCss();
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcHeaderComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClick.emit($event);
        };
        /**
         * @param {?} isMenuVisible
         * @return {?}
         */
        DxcHeaderComponent.prototype.checkMenuVisible = /**
         * @param {?} isMenuVisible
         * @return {?}
         */
        function (isMenuVisible) {
            return emotion.css(templateObject_4$7 || (templateObject_4$7 = __makeTemplateObject(["\n      transform: ", ";\n      opacity: ", ";\n    "], ["\n      transform: ", ";\n      opacity: ", ";\n    "])), isMenuVisible ? "translateX(0)" : "translateX(100vw)", isMenuVisible ? "1" : "0.96");
        };
        /**
         * @private
         * @param {?} theme
         * @return {?}
         */
        DxcHeaderComponent.prototype.getThemeLogo = /**
         * @private
         * @param {?} theme
         * @return {?}
         */
        function (theme) {
            if (theme === "light") {
                return emotion.css(templateObject_5$6 || (templateObject_5$6 = __makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--black, black);\n          color: var(--white, white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white, white);\n            color: var(--black, black);\n          }\n          border-bottom: 2px solid var(--black, black);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--black, black);\n          color: var(--white, white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white, white);\n            color: var(--black, black);\n          }\n          border-bottom: 2px solid var(--black, black);\n        }\n      "])));
            }
            else {
                return emotion.css(templateObject_6$5 || (templateObject_6$5 = __makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--white, white);\n          color: var(--black, black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black, black);\n            color: var(--white, white);\n          }\n          border-bottom: 2px solid var(--white, white);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--white, white);\n          color: var(--black, black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black, black);\n            color: var(--white, white);\n          }\n          border-bottom: 2px solid var(--white, white);\n        }\n      "])));
            }
        };
        /**
         * @return {?}
         */
        DxcHeaderComponent.prototype.getLogoDxc = /**
         * @return {?}
         */
        function () {
            if (this.theme === 'light') {
                return this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
            }
            else {
                return !this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcHeaderComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_7$5 || (templateObject_7$5 = __makeTemplateObject(["\n      display: block;\n      width: 100%;\n      ", "\n      .headerAnchor {\n        display: flex;\n      }\n      .mat-toolbar {\n        font-size: unset;\n        .mat-toolbar-row {\n          min-height: 64px;\n        }\n        &.underlined {\n          min-height: 62px;\n          .mat-toolbar-row {\n            min-height: 62px;\n          }\n        }\n      }\n      mat-toolbar-row.mat-toolbar-row,\n      .mat-toolbar-row {\n        padding: 0 0px 0 20px;\n        display: flex;\n        justify-content: space-between;\n        height: auto;\n      }\n      ", "\n      .dxc-logo,\n        img {\n          max-height: 32px;\n          width: auto;\n          vertical-align: middle;\n\n          &:hover {\n            cursor: pointer;\n          }\n      }\n      .content {\n        display: flex;\n        justify-content: flex-end;\n        align-items: center;\n        flex-wrap: wrap;\n        width: 100%;\n        overflow: hidden;\n        font-family: \"Open Sans\", sans-serif;\n        ", "\n      }\n\n      .hamburger {\n        padding: ", ";\n        .hamburgerItem {\n          display: flex;\n          flex-direction: column;\n          justify-content: center;\n          align-items: center;\n          width: 54px;\n          &:hover {\n            cursor: pointer;\n            background-color: ", ";\n          }\n          .hamburgerIcon {\n            width: 24px;\n            height: 24px;\n            svg path {\n              fill: ", ";\n            }\n          }\n          .hamburgerTitle {\n            font-size: 10px;\n            text-transform: uppercase;\n            font-weight: 600;\n            line-height: 14px;\n          }\n        }\n      }\n      .overlay {\n        position: fixed;\n        top: 0;\n        left: 0;\n        width: 100vw;\n        height: 100vh;\n        background-color: #000000b3;\n        visibility: ", ";\n        opacity: ", ";\n        display: ", ";\n        transition: opacity 0.2s 0.2s ease-in-out;\n        z-index: 900;\n      }\n    "], ["\n      display: block;\n      width: 100%;\n      ", "\n      .headerAnchor {\n        display: flex;\n      }\n      .mat-toolbar {\n        font-size: unset;\n        .mat-toolbar-row {\n          min-height: 64px;\n        }\n        &.underlined {\n          min-height: 62px;\n          .mat-toolbar-row {\n            min-height: 62px;\n          }\n        }\n      }\n      mat-toolbar-row.mat-toolbar-row,\n      .mat-toolbar-row {\n        padding: 0 0px 0 20px;\n        display: flex;\n        justify-content: space-between;\n        height: auto;\n      }\n      ", "\n      .dxc-logo,\n        img {\n          max-height: 32px;\n          width: auto;\n          vertical-align: middle;\n\n          &:hover {\n            cursor: pointer;\n          }\n      }\n      .content {\n        display: flex;\n        justify-content: flex-end;\n        align-items: center;\n        flex-wrap: wrap;\n        width: 100%;\n        overflow: hidden;\n        font-family: \"Open Sans\", sans-serif;\n        ", "\n      }\n\n      .hamburger {\n        padding: ", ";\n        .hamburgerItem {\n          display: flex;\n          flex-direction: column;\n          justify-content: center;\n          align-items: center;\n          width: 54px;\n          &:hover {\n            cursor: pointer;\n            background-color: ",
                ";\n          }\n          .hamburgerIcon {\n            width: 24px;\n            height: 24px;\n            svg path {\n              fill: ",
                ";\n            }\n          }\n          .hamburgerTitle {\n            font-size: 10px;\n            text-transform: uppercase;\n            font-weight: 600;\n            line-height: 14px;\n          }\n        }\n      }\n      .overlay {\n        position: fixed;\n        top: 0;\n        left: 0;\n        width: 100vw;\n        height: 100vh;\n        background-color: #000000b3;\n        visibility: ", ";\n        opacity: ", ";\n        display: ",
                ";\n        transition: opacity 0.2s 0.2s ease-in-out;\n        z-index: 900;\n      }\n    "])), this.getBottomMargin(inputs.margin), this.getThemeLogo(inputs.theme), this.utils.getPaddings(inputs.padding), this.utils.getPaddings(inputs.padding), (inputs.theme === "light" &&
                inputs.underline) ||
                (inputs.theme === "dark" && !inputs.underline)
                ? "var(--lightGrey, #D9D9D9)"
                : "var(--darkGrey, #666666)", (inputs.theme === "light" && inputs.underline) ||
                (inputs.theme === "dark" && !inputs.underline)
                ? "var(--black, black)"
                : "var(--white, white)", inputs.isMenuVisible ? "visible" : "hidden", inputs.isMenuVisible ? "1" : "0", inputs.innerWidth <= responsiveSizes.mobileLarge
                ? "none"
                : "");
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcHeaderComponent.prototype.getResponsiveMenuStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_8$5 || (templateObject_8$5 = __makeTemplateObject(["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey, #D9D9D9);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black, black);\n      width: ", ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "], ["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey, #D9D9D9);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black, black);\n      width: ",
                ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "])), inputs.innerWidth <= responsiveSizes.laptop &&
                inputs.innerWidth > responsiveSizes.mobileLarge
                ? "calc(60vw - 40px)"
                : "calc(100vw - 40px)", this.checkMenuVisible(inputs.isMenuVisible));
        };
        DxcHeaderComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-header",
                        template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\">\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n",
                        providers: [CssUtils],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        DxcHeaderComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcHeaderComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            theme: [{ type: core.Input }],
            underline: [{ type: core.Input }],
            logoSrc: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            onResize: [{ type: core.HostListener, args: ["window:resize", ["$event"],] }]
        };
        return DxcHeaderComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcHeaderComponent.prototype.className;
        /** @type {?} */
        DxcHeaderComponent.prototype.theme;
        /** @type {?} */
        DxcHeaderComponent.prototype.underline;
        /** @type {?} */
        DxcHeaderComponent.prototype.logoSrc;
        /** @type {?} */
        DxcHeaderComponent.prototype.margin;
        /** @type {?} */
        DxcHeaderComponent.prototype.padding;
        /** @type {?} */
        DxcHeaderComponent.prototype.onClick;
        /** @type {?} */
        DxcHeaderComponent.prototype.isResponsive;
        /** @type {?} */
        DxcHeaderComponent.prototype.isMenuVisible;
        /** @type {?} */
        DxcHeaderComponent.prototype.innerWidth;
        /** @type {?} */
        DxcHeaderComponent.prototype.responsiveMenu;
        /** @type {?} */
        DxcHeaderComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcHeaderComponent.prototype.utils;
    }
    var templateObject_1$c, templateObject_2$b, templateObject_3$a, templateObject_4$7, templateObject_5$6, templateObject_6$5, templateObject_7$5, templateObject_8$5;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-header/dxc-header.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCHeaderModule = /** @class */ (function () {
        function DXCHeaderModule() {
        }
        DXCHeaderModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcHeaderComponent],
                        imports: [
                            common.CommonModule,
                            material.MatToolbarModule
                        ],
                        exports: [DxcHeaderComponent]
                    },] }
        ];
        return DXCHeaderModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-table/dxc-table.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTableComponent = /** @class */ (function () {
        function DxcTableComponent(utils) {
            this.utils = utils;
            this.defaultInputs = new rxjs.BehaviorSubject({});
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcTableComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcTableComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcTableComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$d || (templateObject_1$d = __makeTemplateObject(["\n      div#divTable{\n        ", "\n      }  \n\n      table {\n        border-collapse: collapse;\n        width: 100%;\n      \n        & tr {\n          border-bottom: 1px solid var(--lightGrey, #D9D9D9);\n        }\n\n        & td {\n          color: var(--darkGrey, #666666);\n          min-height: 48px;\n        }\n\n        & th {\n          padding: 16px 20px 16px 40px;\n          min-height: 60px;\n        }\n\n        & td {\n          padding: 14px 20px 12px 40px;\n        }\n\n        & th {\n          text-align: left;\n          text-transform: uppercase;\n          font-size: 14px;\n          font-weight: 100;\n          background-color: var(--black, black);\n          color: var(--white, white);\n        }\n\n        & th:first-child {\n          border-radius: 4px 0px 0px 0px;\n        }\n\n        & th:nth-child(3) {\n          border-radius: 0px 4px 0px 0px;\n        }\n\n      }\n    "], ["\n      div#divTable{\n        ", "\n      }  \n\n      table {\n        border-collapse: collapse;\n        width: 100%;\n      \n        & tr {\n          border-bottom: 1px solid var(--lightGrey, #D9D9D9);\n        }\n\n        & td {\n          color: var(--darkGrey, #666666);\n          min-height: 48px;\n        }\n\n        & th {\n          padding: 16px 20px 16px 40px;\n          min-height: 60px;\n        }\n\n        & td {\n          padding: 14px 20px 12px 40px;\n        }\n\n        & th {\n          text-align: left;\n          text-transform: uppercase;\n          font-size: 14px;\n          font-weight: 100;\n          background-color: var(--black, black);\n          color: var(--white, white);\n        }\n\n        & th:first-child {\n          border-radius: 4px 0px 0px 0px;\n        }\n\n        & th:nth-child(3) {\n          border-radius: 0px 4px 0px 0px;\n        }\n\n      }\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcTableComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-table",
                        template: "<div id=\"divTable\">\r\n    <table>\r\n        <ng-content></ng-content>\r\n    </table>\r\n</div>",
                        providers: [CssUtils]
                    }] }
        ];
        /** @nocollapse */
        DxcTableComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcTableComponent.propDecorators = {
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }]
        };
        return DxcTableComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTableComponent.prototype.margin;
        /** @type {?} */
        DxcTableComponent.prototype.className;
        /** @type {?} */
        DxcTableComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcTableComponent.prototype.utils;
    }
    var templateObject_1$d;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-table/dxc-table.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTableModule = /** @class */ (function () {
        function DxcTableModule() {
        }
        DxcTableModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcTableComponent],
                        imports: [
                            common.CommonModule,
                            material.MatButtonModule,
                            material.MatIconModule
                        ],
                        exports: [DxcTableComponent]
                    },] }
        ];
        return DxcTableModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tag/dxc-tag.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTagComponent = /** @class */ (function () {
        function DxcTagComponent(utils) {
            this.utils = utils;
            this.isHovered = false;
            this.onClick = new core.EventEmitter();
            this.isClickDefined = false;
            this.styledLink = emotion.css(templateObject_1$e || (templateObject_1$e = __makeTemplateObject(["\n    text-decoration: none;\n  "], ["\n    text-decoration: none;\n  "])));
            this.defaultInputs = new rxjs.BehaviorSubject({
                size: "fitContent",
                iconSrc: null,
                iconBgColor: "black",
                label: false,
                linkHref: null,
                labelPosition: "after",
                margin: null
            });
            this.sizes = {
                small: "42px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.tagLabel = emotion.css(templateObject_2$c || (templateObject_2$c = __makeTemplateObject(["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "], ["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "])));
        }
        /**
         * @return {?}
         */
        DxcTagComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.isClickDefined = this.onClick.observers.length > 0;
            this.styleDxcTag = "" + this.setDxcTagDynamicStyle(this.defaultInputs.getValue());
            this.tagContent = "" + this.setTagContentDynamicStyle(this.defaultInputs.getValue());
            this.iconContainer = "" + this.setIconContainerDynamicStyle(this.defaultInputs.getValue());
            this.shadowDepth = this.getShadowDepth();
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcTagComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.styleDxcTag = "" + this.setDxcTagDynamicStyle(this.defaultInputs.getValue());
            this.tagContent = "" + this.setTagContentDynamicStyle(this.defaultInputs.getValue());
            this.iconContainer = "" + this.setIconContainerDynamicStyle(this.defaultInputs.getValue());
            this.shadowDepth = this.getShadowDepth();
        };
        /**
         * @return {?}
         */
        DxcTagComponent.prototype.mouseEnter = /**
         * @return {?}
         */
        function () {
            this.isHovered = true;
            this.shadowDepth = this.getShadowDepth();
        };
        /**
         * @return {?}
         */
        DxcTagComponent.prototype.mouseLeave = /**
         * @return {?}
         */
        function () {
            this.isHovered = false;
            this.shadowDepth = this.getShadowDepth();
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTagComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClick.emit($event);
        };
        /**
         * @return {?}
         */
        DxcTagComponent.prototype.getShadowDepth = /**
         * @return {?}
         */
        function () {
            return (this.isHovered && (this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined))) ? '2' : '1';
        };
        /**
         * @param {?} input
         * @return {?}
         */
        DxcTagComponent.prototype.setDxcTagDynamicStyle = /**
         * @param {?} input
         * @return {?}
         */
        function (input) {
            return emotion.css(templateObject_5$7 || (templateObject_5$7 = __makeTemplateObject(["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "], ["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "])), this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined) ? emotion.css(templateObject_3$b || (templateObject_3$b = __makeTemplateObject(["cursor: pointer"], ["cursor: pointer"]))) : emotion.css(templateObject_4$8 || (templateObject_4$8 = __makeTemplateObject(["cursor: unset"], ["cursor: unset"]))), this.utils.getMargins(input.margin));
        };
        /**
         * @param {?} input
         * @return {?}
         */
        DxcTagComponent.prototype.setTagContentDynamicStyle = /**
         * @param {?} input
         * @return {?}
         */
        function (input) {
            return emotion.css(templateObject_8$6 || (templateObject_8$6 = __makeTemplateObject(["\n      display: inline-flex;\n      align-items: center;\n      background-color: white;\n      ", ";\n      ", ";\n    "], ["\n      display: inline-flex;\n      align-items: center;\n      background-color: white;\n      ", ";\n      ", ";\n    "])), this.utils.calculateWidth(this.sizes, input), input.labelPosition && input.labelPosition != null && input.labelPosition === "before" ? emotion.css(templateObject_6$6 || (templateObject_6$6 = __makeTemplateObject(["flex-direction: row-reverse"], ["flex-direction: row-reverse"]))) : emotion.css(templateObject_7$6 || (templateObject_7$6 = __makeTemplateObject(["flex-direction: row"], ["flex-direction: row"]))));
        };
        /**
         * @param {?} input
         * @return {?}
         */
        DxcTagComponent.prototype.setIconContainerDynamicStyle = /**
         * @param {?} input
         * @return {?}
         */
        function (input) {
            return emotion.css(templateObject_11$1 || (templateObject_11$1 = __makeTemplateObject(["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "], ["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "])), input.iconBgColor ? emotion.css(templateObject_9$3 || (templateObject_9$3 = __makeTemplateObject(["background:  ", ""], ["background:  ", ""])), input.iconBgColor) : emotion.css(templateObject_10$2 || (templateObject_10$2 = __makeTemplateObject(["background:black"], ["background:black"]))));
        };
        DxcTagComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-tag',
                        template: "<div [class]=\"styleDxcTag\" (mouseenter) =\"mouseEnter()\"  (mouseleave) =\"mouseLeave()\" \r\n      (click)=\"onClickHandler($event)\">\r\n    <dxc-box *ngIf=\"linkHref == null\" [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n        <div [class]=\"tagContent\">\r\n                <div [class]=\"iconContainer\">\r\n                    <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                </div>\r\n                <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                    {{label}}\r\n                </div>\r\n        </div>\r\n    </dxc-box>\r\n    <div *ngIf=\"linkHref!=null\">\r\n        <a [class]=\"styledLink\" href=\"{{linkHref}}\">\r\n            <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n                <div [class]=\"tagContent\">\r\n                        <div [class]=\"iconContainer\">\r\n                            <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                        </div>\r\n                        <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                            {{label}}\r\n                        </div>\r\n                </div>\r\n            </dxc-box>\r\n        </a>\r\n    </div>\r\n</div>",
                        providers: [CssUtils],
                        styles: [".tagIcon{padding:10px 12px;height:23px}"]
                    }] }
        ];
        /** @nocollapse */
        DxcTagComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcTagComponent.propDecorators = {
            size: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            iconBgColor: [{ type: core.Input }],
            label: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            linkHref: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            onClick: [{ type: core.Output }]
        };
        return DxcTagComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTagComponent.prototype.isHovered;
        /** @type {?} */
        DxcTagComponent.prototype.size;
        /** @type {?} */
        DxcTagComponent.prototype.iconSrc;
        /** @type {?} */
        DxcTagComponent.prototype.iconBgColor;
        /** @type {?} */
        DxcTagComponent.prototype.label;
        /** @type {?} */
        DxcTagComponent.prototype.labelPosition;
        /** @type {?} */
        DxcTagComponent.prototype.linkHref;
        /** @type {?} */
        DxcTagComponent.prototype.margin;
        /** @type {?} */
        DxcTagComponent.prototype.onClick;
        /** @type {?} */
        DxcTagComponent.prototype.isClickDefined;
        /** @type {?} */
        DxcTagComponent.prototype.styleDxcTag;
        /** @type {?} */
        DxcTagComponent.prototype.tagContent;
        /** @type {?} */
        DxcTagComponent.prototype.iconContainer;
        /** @type {?} */
        DxcTagComponent.prototype.shadowDepth;
        /** @type {?} */
        DxcTagComponent.prototype.styledLink;
        /** @type {?} */
        DxcTagComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcTagComponent.prototype.sizes;
        /** @type {?} */
        DxcTagComponent.prototype.tagLabel;
        /**
         * @type {?}
         * @private
         */
        DxcTagComponent.prototype.utils;
    }
    var templateObject_1$e, templateObject_2$c, templateObject_3$b, templateObject_4$8, templateObject_5$7, templateObject_6$6, templateObject_7$6, templateObject_8$6, templateObject_9$3, templateObject_10$2, templateObject_11$1;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tag/dxc-tag.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTagModule = /** @class */ (function () {
        function DxcTagModule() {
        }
        DxcTagModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcTagComponent],
                        imports: [
                            common.CommonModule,
                            material.MatIconModule,
                            DxcBoxModule
                        ],
                        exports: [DxcTagComponent],
                        entryComponents: [DxcBoxComponent]
                    },] }
        ];
        return DxcTagModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-progressbar/dxc-progressbar.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcProgressbarComponent = /** @class */ (function () {
        function DxcProgressbarComponent(utils) {
            this.utils = utils;
            this.mode = "indeterminate";
            this.theme = "light";
            this.overlay = false;
            this.isLight = true;
            this.isDark = false;
            this.isAbsolute = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                showValue: false,
                mode: "large"
            });
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcProgressbarComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            if (this.value || this.value === 0) {
                if (this.value <= 100 && this.value >= 0) {
                    this.mode = "determinate";
                }
                else {
                    if (this.value > 100) {
                        this.mode = "determinate";
                        this.value = 100;
                    }
                    else if (this.value < 0) {
                        this.mode = "determinate";
                        this.value = 0;
                    }
                    else {
                        this.value = undefined;
                        this.mode = "indeterminate";
                    }
                }
            }
            else {
                this.mode = "indeterminate";
            }
            if (this.overlay === true) {
                this.isAbsolute = true;
            }
            else {
                this.isAbsolute = false;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcProgressbarComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.value) {
                this.mode = "determinate";
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcProgressbarComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_3$c || (templateObject_3$c = __makeTemplateObject(["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "], ["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ",
                "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "])), this.utils.getMargins(inputs.margin), inputs.overlay
                ? emotion.css(templateObject_1$f || (templateObject_1$f = __makeTemplateObject(["\n                background-color: rgba(0, 0, 0, 0.7);\n              "], ["\n                background-color: rgba(0, 0, 0, 0.7);\n              "]))) : emotion.css(templateObject_2$d || (templateObject_2$d = __makeTemplateObject(["\n                background-color: transparent;\n              "], ["\n                background-color: transparent;\n              "]))));
        };
        DxcProgressbarComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-progressbar",
                        template: "<div class=\"progressContainer\" [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;justify-content:center;align-items:center;top:0;left:0;flex-direction:column;position:fixed;z-index:3120;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow,#ffed00)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:inline-flex;justify-content:flex-end;width:5%}", ":host.light{color:var(--white,#fff)}:host.light .notOverlayed{color:var(--black,#000)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white,#fff)}:host.dark .notOverlayed{color:var(--white,#fff)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
                    }] }
        ];
        /** @nocollapse */
        DxcProgressbarComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcProgressbarComponent.propDecorators = {
            theme: [{ type: core.Input }],
            value: [{ type: core.Input }],
            label: [{ type: core.Input }],
            showValue: [{ type: core.Input }],
            overlay: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }],
            isAbsolute: [{ type: core.HostBinding, args: ["class.absolute",] }]
        };
        return DxcProgressbarComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcProgressbarComponent.prototype.mode;
        /** @type {?} */
        DxcProgressbarComponent.prototype.theme;
        /** @type {?} */
        DxcProgressbarComponent.prototype.value;
        /** @type {?} */
        DxcProgressbarComponent.prototype.label;
        /** @type {?} */
        DxcProgressbarComponent.prototype.showValue;
        /** @type {?} */
        DxcProgressbarComponent.prototype.overlay;
        /** @type {?} */
        DxcProgressbarComponent.prototype.margin;
        /** @type {?} */
        DxcProgressbarComponent.prototype.className;
        /** @type {?} */
        DxcProgressbarComponent.prototype.isLight;
        /** @type {?} */
        DxcProgressbarComponent.prototype.isDark;
        /** @type {?} */
        DxcProgressbarComponent.prototype.isAbsolute;
        /** @type {?} */
        DxcProgressbarComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcProgressbarComponent.prototype.utils;
    }
    var templateObject_1$f, templateObject_2$d, templateObject_3$c;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-progressbar/dxc-progressbar.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcProgressbarModule = /** @class */ (function () {
        function DxcProgressbarModule() {
        }
        DxcProgressbarModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcProgressbarComponent],
                        imports: [common.CommonModule, material.MatProgressBarModule],
                        exports: [DxcProgressbarComponent]
                    },] }
        ];
        return DxcProgressbarModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-radio/dxc-radio.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcRadioComponent = /** @class */ (function () {
        function DxcRadioComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                checked: false,
                theme: "light",
                disabled: false,
                disableRipple: false,
                label: null,
                name: "",
                required: false,
                labelPosition: "after",
                margin: null,
                size: "fitContent",
                value: null
            });
            this.sizes = {
                small: "120px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.onChange = new core.EventEmitter();
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcRadioComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.renderedChecked = this.checked;
            this.labelPosition === "before" ? "before" : "after";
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcRadioComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_1$g || (templateObject_1$g = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @return {?}
         */
        DxcRadioComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedChecked = this.checked;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcRadioComponent.prototype.onValueChange = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onChange.emit($event.source.checked);
            if (this.checked === undefined || this.checked === null) {
                this.renderedChecked = $event.source.checked;
            }
            else {
                $event.source.checked = this.renderedChecked;
                $event.source._inputElement.nativeElement.checked = this.renderedChecked;
            }
        };
        /**
         * @param {?} labelPosition
         * @return {?}
         */
        DxcRadioComponent.prototype.setTextAlign = /**
         * @param {?} labelPosition
         * @return {?}
         */
        function (labelPosition) {
            if (labelPosition === "before") {
                return emotion.css(templateObject_2$e || (templateObject_2$e = __makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcRadioComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_6$7 || (templateObject_6$7 = __makeTemplateObject(["\n      display: inline-flex;\n\n      ", "\n      ", "\n      mat-radio-button {\n        width: 100%;\n        .mat-radio-label {\n          white-space: normal;\n          .mat-radio-label-content {\n            padding: 0px !important;\n            width: calc(100% - 50px);\n            ", "\n          }\n          .mat-radio-required {\n            margin-right: 1px;\n          }\n          display: inline-flex;\n          align-items: center;\n\n          .mat-radio-container {\n            ", "\n\n            .mat-radio-frame {\n              border-radius: 4px;\n            }\n          }\n        }\n\n        &.mat-radio-disabled {\n          .mat-radio-label {\n            cursor: not-allowed;\n          }\n        }\n      }\n    "], ["\n      display: inline-flex;\n\n      ", "\n      ", "\n      mat-radio-button {\n        width: 100%;\n        .mat-radio-label {\n          white-space: normal;\n          .mat-radio-label-content {\n            padding: 0px !important;\n            width: calc(100% - 50px);\n            ", "\n          }\n          .mat-radio-required {\n            margin-right: 1px;\n          }\n          display: inline-flex;\n          align-items: center;\n\n          .mat-radio-container {\n            ",
                "\n\n            .mat-radio-frame {\n              border-radius: 4px;\n            }\n          }\n        }\n\n        &.mat-radio-disabled {\n          .mat-radio-label {\n            cursor: not-allowed;\n          }\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.setTextAlign(inputs.labelPosition), inputs.labelPosition === "after"
                ? emotion.css(templateObject_3$d || (templateObject_3$d = __makeTemplateObject(["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : inputs.labelPosition === "before"
                ? emotion.css(templateObject_4$9 || (templateObject_4$9 = __makeTemplateObject(["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : emotion.css(templateObject_5$8 || (templateObject_5$8 = __makeTemplateObject([""], [""]))));
        };
        /**
         * @return {?}
         */
        DxcRadioComponent.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this.utils = null;
        };
        DxcRadioComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-radio",
                        template: "<mat-radio-button\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onValueChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"renderedChecked\"\r\n  [value]=\"value\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light{display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed,#d0011b)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:inline-flex;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey,#666)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed,#ff6161)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black,#000)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow,#ffed00);background-color:var(--yellow,#ffed00)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey,#666)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcRadioComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcRadioComponent.propDecorators = {
            checked: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            required: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            value: [{ type: core.Input }],
            onChange: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }]
        };
        return DxcRadioComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcRadioComponent.prototype.checked;
        /** @type {?} */
        DxcRadioComponent.prototype.theme;
        /** @type {?} */
        DxcRadioComponent.prototype.disableRipple;
        /** @type {?} */
        DxcRadioComponent.prototype.disabled;
        /** @type {?} */
        DxcRadioComponent.prototype.label;
        /** @type {?} */
        DxcRadioComponent.prototype.name;
        /** @type {?} */
        DxcRadioComponent.prototype.required;
        /** @type {?} */
        DxcRadioComponent.prototype.labelPosition;
        /** @type {?} */
        DxcRadioComponent.prototype.margin;
        /** @type {?} */
        DxcRadioComponent.prototype.size;
        /** @type {?} */
        DxcRadioComponent.prototype.value;
        /** @type {?} */
        DxcRadioComponent.prototype.onChange;
        /** @type {?} */
        DxcRadioComponent.prototype.className;
        /** @type {?} */
        DxcRadioComponent.prototype.isLight;
        /** @type {?} */
        DxcRadioComponent.prototype.isDark;
        /** @type {?} */
        DxcRadioComponent.prototype.renderedChecked;
        /** @type {?} */
        DxcRadioComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcRadioComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcRadioComponent.prototype.utils;
    }
    var templateObject_1$g, templateObject_2$e, templateObject_3$d, templateObject_4$9, templateObject_5$8, templateObject_6$7;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-radio/dxc-radio.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcRadioModule = /** @class */ (function () {
        function DxcRadioModule() {
        }
        DxcRadioModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcRadioComponent],
                        imports: [
                            common.CommonModule,
                            forms.FormsModule,
                            material.MatRadioModule,
                        ],
                        exports: [DxcRadioComponent]
                    },] }
        ];
        return DxcRadioModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-select/dxc-select.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSelectComponent = /** @class */ (function () {
        function DxcSelectComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.onlyHasIcons = false;
            this.theme = "light";
            this.disableRipple = false;
            this.disabled = false;
            this.required = false;
            this.iconPosition = "before";
            this.size = "fillParent";
            this.disableOptionCentering = true;
            this.onChange = new core.EventEmitter();
            this.iconsToShow = []; //Auxiliar property used to get iconName for several values
            //Auxiliar property used to get iconName for several values
            this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
            //The value is not the correct valur to display. Use label instead
            this.showIcon = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                multiple: false,
                disableRipple: true,
                disabled: false,
                required: false,
                iconPosition: "before",
                label: "",
                size: "medium",
                disableOptionCentering: true
            });
            this.sizes = {
                small: "60px",
                medium: "240px",
                large: "480px",
                fillParent: "100%"
            };
        }
        /**
         * @return {?}
         */
        DxcSelectComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedValue = this.value;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.renderedValue) {
                this.getIconAndLabelByValue(this.renderedValue);
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcSelectComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.hasOptionsOnlyIcons();
            this.renderedValue = this.value;
            if (this._dxcSelect)
                this._dxcSelect.writeValue(this.renderedValue);
            this.getIconAndLabelByValue(this.renderedValue);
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcSelectComponent.prototype.valueChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            // if (this.value === undefined || this.value === null) {
            //   this.renderedValue = $event.value;
            //   this.getIconAndLabelByValue(this.renderedValue);
            // } else {
            //   this.renderedValue = $event.value;
            //   $event.source._selectionModel.clear();
            //   $event.source.writeValue(this.renderedValue);
            //   $event.value = this.renderedValue;
            // }
            if (this.value === undefined || this.value === null) {
                this.renderedValue = $event.value;
                this.getIconAndLabelByValue(this.renderedValue);
            }
            this.renderedValue = $event.value;
            this.getIconAndLabelByValue(this.renderedValue);
            this.value = $event.value;
            this.onChange.emit($event.value);
        };
        /**
         * @return {?}
         */
        DxcSelectComponent.prototype.hasOptionsOnlyIcons = /**
         * @return {?}
         */
        function () {
            if (this.options) {
                this.onlyHasIcons = this.options.every((/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) { return option.iconName && !option.label; }));
            }
        };
        /**
         * @param {?} value
         * @return {?}
         */
        DxcSelectComponent.prototype.getIconAndLabelByValue = /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            var _this = this;
            this.showIcon = false;
            this.iconsToShow = [];
            this.labeltoShow = [];
            /** @type {?} */
            var multipleValue = util.isArray(value) ? value : [value];
            multipleValue.map((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (_this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                function (selVal) { return selVal.value == value; }))[0]) {
                    if (_this.options.filter((/**
                     * @param {?} selVal
                     * @return {?}
                     */
                    function (selVal) { return selVal.value == value; }))[0].iconName) {
                        _this.showIcon = true;
                    }
                    else {
                        _this.showIcon = false;
                    }
                    _this.iconsToShow.push(_this.options.filter((/**
                     * @param {?} selVal
                     * @return {?}
                     */
                    function (selVal) { return selVal.value == value; }))[0].iconName);
                    _this.labeltoShow.push(_this.options.filter((/**
                     * @param {?} selVal
                     * @return {?}
                     */
                    function (selVal) { return selVal.value == value; }))[0].label);
                }
            }));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSelectComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$h || (templateObject_1$h = __makeTemplateObject(["\n      ", "\n      ", "\n    "], ["\n      ", "\n      ", "\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs));
        };
        DxcSelectComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-select",
                        template: "<mat-form-field>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select [id]=\"name\" role=\"listbox\" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n    [disabled]=\"disabled\" [multiple]=\"multiple\" [disableOptionCentering]=\"disableOptionCentering\" [value]=\"renderedValue\" [aria-labelledby]=\"arialabelledby\">\r\n     <mat-select-trigger>\r\n   <mat-icon *ngIf=\"showIcon\"  class=\"mat-icon material-icons icon-color\">{{iconsToShow}}</mat-icon>\r\n     <span>{{ labeltoShow }}</span>\r\n     </mat-select-trigger>\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <mat-icon *ngIf=\"option.iconName\"  class=\"mat-icon material-icons icon-color\">{{option.iconName }}</mat-icon>\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field>",
                        providers: [CssUtils],
                        styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:flex;flex-grow:unset;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite,#eee)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow,#ffed00)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black,#000);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey,#d9d9d9)}:host mat-select-trigger{display:flex}:host mat-select-trigger div{display:flex}:host mat-select-trigger div.icon-after{justify-content:flex-end;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey,#d9d9d9)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{flex-direction:row-reverse;justify-content:flex-end;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}::ng-deep .cdk-overlay-pane{transform:translateX(0)!important}.icon-color{font-size:17px;color:#6f2c91!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black,#000)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey,#666)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSelectComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcSelectComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            onlyHasIcons: [{ type: core.HostBinding, args: ["class.select-icons",] }],
            theme: [{ type: core.Input }],
            multiple: [{ type: core.Input }],
            value: [{ type: core.Input }],
            options: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            name: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            label: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            arialabelledby: [{ type: core.Input }],
            disableOptionCentering: [{ type: core.Input }],
            onChange: [{ type: core.Output }],
            _dxcSelect: [{ type: core.ViewChild, args: ['dxcSelect', { static: false },] }]
        };
        return DxcSelectComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcSelectComponent.prototype.className;
        /** @type {?} */
        DxcSelectComponent.prototype.isLight;
        /** @type {?} */
        DxcSelectComponent.prototype.isDark;
        /** @type {?} */
        DxcSelectComponent.prototype.onlyHasIcons;
        /** @type {?} */
        DxcSelectComponent.prototype.theme;
        /** @type {?} */
        DxcSelectComponent.prototype.multiple;
        /** @type {?} */
        DxcSelectComponent.prototype.value;
        /** @type {?} */
        DxcSelectComponent.prototype.options;
        /** @type {?} */
        DxcSelectComponent.prototype.disableRipple;
        /** @type {?} */
        DxcSelectComponent.prototype.disabled;
        /** @type {?} */
        DxcSelectComponent.prototype.required;
        /** @type {?} */
        DxcSelectComponent.prototype.name;
        /** @type {?} */
        DxcSelectComponent.prototype.iconPosition;
        /** @type {?} */
        DxcSelectComponent.prototype.label;
        /** @type {?} */
        DxcSelectComponent.prototype.margin;
        /** @type {?} */
        DxcSelectComponent.prototype.size;
        /** @type {?} */
        DxcSelectComponent.prototype.arialabelledby;
        /** @type {?} */
        DxcSelectComponent.prototype.disableOptionCentering;
        /** @type {?} */
        DxcSelectComponent.prototype.onChange;
        /** @type {?} */
        DxcSelectComponent.prototype.renderedValue;
        /** @type {?} */
        DxcSelectComponent.prototype.iconsToShow;
        /** @type {?} */
        DxcSelectComponent.prototype.labeltoShow;
        /** @type {?} */
        DxcSelectComponent.prototype.showIcon;
        /** @type {?} */
        DxcSelectComponent.prototype._dxcSelect;
        /** @type {?} */
        DxcSelectComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcSelectComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcSelectComponent.prototype.utils;
    }
    var templateObject_1$h;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-select/dxc-select.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCSelectModule = /** @class */ (function () {
        function DXCSelectModule() {
        }
        DXCSelectModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcSelectComponent],
                        imports: [
                            common.CommonModule,
                            material.MatSelectModule,
                            material.MatIconModule,
                            material.MatFormFieldModule,
                            ThemeModule,
                            forms.FormsModule
                        ],
                        exports: [DxcSelectComponent]
                    },] }
        ];
        return DXCSelectModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-slider/dxc-slider.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSliderComponent = /** @class */ (function () {
        function DxcSliderComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.isDisabled = false;
            //Default values
            this.minValue = 0;
            this.maxValue = 100;
            this.step = 1;
            this._showLimitsValues = false;
            this._showInput = false;
            this.theme = "light";
            this.onDragEnd = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.inputMargin = { left: 'medium', top: 'xxsmall' };
            this.defaultInputs = new rxjs.BehaviorSubject({
                minValue: 0,
                maxValue: 100,
                step: 1,
                showLimitsValues: false,
                showInput: false,
                value: 0,
                theme: "light",
                name: null,
                disabled: false,
                required: false,
                margin: null,
                size: null
            });
            this.sizes = {
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
        }
        Object.defineProperty(DxcSliderComponent.prototype, "showLimitsValues", {
            get: /**
             * @return {?}
             */
            function () { return this._showLimitsValues; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._showLimitsValues = coercion.coerceBooleanProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcSliderComponent.prototype, "showInput", {
            get: /**
             * @return {?}
             */
            function () { return this._showInput; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._showInput = coercion.coerceBooleanProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DxcSliderComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedValue = this.value;
            this.updateStyles(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcSliderComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            this.tickInterval = this.step > 1 ? 1 : 0;
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.isDisabled = this.disabled;
            this.renderedValue = this.value;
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.updateStyles(this.defaultInputs.getValue());
        };
        /**
         * @private
         * @param {?} inputs
         * @return {?}
         */
        DxcSliderComponent.prototype.updateStyles = /**
         * @private
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            this.className = "" + this.getDynamicStyle(inputs);
            this.minValueClass = "" + this.getMinLabelContainerClass();
            this.maxValueClass = "" + this.getMaxLabelContainerClass(inputs);
        };
        /**
         * Executed while  slider value moves or when user press a key in input
         *  @param $event
         */
        /**
         * Executed while  slider value moves or when user press a key in input
         * @param {?} $event
         * @return {?}
         */
        DxcSliderComponent.prototype.valueChanged = /**
         * Executed while  slider value moves or when user press a key in input
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            /** @type {?} */
            var newValue = ($event.target ? $event.target.value : $event.value) * 1;
            newValue = (newValue < this.minValue ? this.minValue : newValue);
            newValue = (newValue > this.maxValue ? this.maxValue : newValue);
            this.onChange.emit(newValue);
            if (this.value === undefined || this.value === null) {
                this.renderedValue = newValue;
            }
            else {
                $event.value = this.renderedValue;
                $event.source._value = this.renderedValue;
                $event.source._percent = this.renderedValue / 100;
            }
        };
        /**
         * controlled dxc-input behaviour
         *
         * @param $event
         */
        /**
         * controlled dxc-input behaviour
         *
         * @param {?} $event
         * @return {?}
         */
        DxcSliderComponent.prototype.inputValueChanged = /**
         * controlled dxc-input behaviour
         *
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            /** @type {?} */
            var newValue = $event * 1;
            newValue = (newValue < this.minValue ? this.minValue : newValue);
            newValue = (newValue > this.maxValue ? this.maxValue : newValue);
            this.onChange.emit(newValue);
            if (this.value === undefined || this.value === null) {
                this.renderedValue = newValue;
            }
        };
        /**
         *  Eexecuted once the user has ended dragging
         * @param $event
         */
        /**
         *  Eexecuted once the user has ended dragging
         * @param {?} $event
         * @return {?}
         */
        DxcSliderComponent.prototype.mouseUp = /**
         *  Eexecuted once the user has ended dragging
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onDragEnd.emit(this.renderedValue);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSliderComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_1$i || (templateObject_1$i = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSliderComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_2$f || (templateObject_2$f = __makeTemplateObject(["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey, #D9D9D9);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n\n    "], ["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey, #D9D9D9);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
        };
        /**
         * @return {?}
         */
        DxcSliderComponent.prototype.getMinLabelContainerClass = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_3$e || (templateObject_3$e = __makeTemplateObject(["    \n      font-size: 16px;\n      margin-right: 15px;\n    "], ["    \n      font-size: 16px;\n      margin-right: 15px;\n    "])));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSliderComponent.prototype.getMaxLabelContainerClass = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_4$a || (templateObject_4$a = __makeTemplateObject(["    \n      font-size: 16px;\n      margin-left: ", ";\n    "], ["    \n      font-size: 16px;\n      margin-left: ", ";\n    "])), inputs.step === 1 ? "15px" : "20px");
        };
        DxcSliderComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-slider",
                        template: "<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"minValueClass\"> {{ minValue }}</span>\r\n<mat-slider\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value]=\"renderedValue\"\r\n  [tickInterval]=\"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"maxValueClass\"> {{ maxValue }}</span>\r\n<dxc-input-text *ngIf=\"showInput\"\r\n  [value]=\"renderedValue\"\r\n  [name]=\"name\"\r\n  [theme]=\"theme\"\r\n  [disabled]=\"disabled\"\r\n  (onChange)=\"inputValueChanged($event)\"\r\n  [size]=\"'small'\"\r\n  [margin]=\"inputMargin\"\r\n></dxc-input-text>\r\n\r\n\r\n",
                        providers: [CssUtils],
                        styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey,#666)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{transform:scale(.7)!important;border-color:var(--lightGrey,#d9d9d9)!important;background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white,#fff)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey,#d9d9d9);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey,#666);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{transform:scale(1.4);opacity:.3;background-color:var(--white,#fff)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow,#ffed00);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white,#fff)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSliderComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcSliderComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            isDisabled: [{ type: core.HostBinding, args: ["class.disabled",] }],
            minValue: [{ type: core.Input }],
            maxValue: [{ type: core.Input }],
            step: [{ type: core.Input }],
            showLimitsValues: [{ type: core.Input }],
            showInput: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            value: [{ type: core.Input }],
            name: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onDragEnd: [{ type: core.Output }],
            onChange: [{ type: core.Output }]
        };
        return DxcSliderComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcSliderComponent.prototype.className;
        /** @type {?} */
        DxcSliderComponent.prototype.isLight;
        /** @type {?} */
        DxcSliderComponent.prototype.isDark;
        /** @type {?} */
        DxcSliderComponent.prototype.isDisabled;
        /** @type {?} */
        DxcSliderComponent.prototype.minValue;
        /** @type {?} */
        DxcSliderComponent.prototype.maxValue;
        /** @type {?} */
        DxcSliderComponent.prototype.step;
        /**
         * @type {?}
         * @private
         */
        DxcSliderComponent.prototype._showLimitsValues;
        /**
         * @type {?}
         * @private
         */
        DxcSliderComponent.prototype._showInput;
        /** @type {?} */
        DxcSliderComponent.prototype.theme;
        /** @type {?} */
        DxcSliderComponent.prototype.value;
        /** @type {?} */
        DxcSliderComponent.prototype.name;
        /** @type {?} */
        DxcSliderComponent.prototype.disabled;
        /** @type {?} */
        DxcSliderComponent.prototype.required;
        /** @type {?} */
        DxcSliderComponent.prototype.margin;
        /** @type {?} */
        DxcSliderComponent.prototype.size;
        /** @type {?} */
        DxcSliderComponent.prototype.onDragEnd;
        /** @type {?} */
        DxcSliderComponent.prototype.onChange;
        /** @type {?} */
        DxcSliderComponent.prototype.tickInterval;
        /** @type {?} */
        DxcSliderComponent.prototype.renderedValue;
        /** @type {?} */
        DxcSliderComponent.prototype.minValueClass;
        /** @type {?} */
        DxcSliderComponent.prototype.maxValueClass;
        /** @type {?} */
        DxcSliderComponent.prototype.inputMargin;
        /** @type {?} */
        DxcSliderComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcSliderComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcSliderComponent.prototype.utils;
    }
    var templateObject_1$i, templateObject_2$f, templateObject_3$e, templateObject_4$a;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-slider/dxc-slider.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSliderModule = /** @class */ (function () {
        function DxcSliderModule() {
        }
        DxcSliderModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcSliderComponent],
                        imports: [
                            common.CommonModule,
                            material.MatSliderModule,
                            forms.FormsModule,
                            DXCInputTextModule
                        ],
                        exports: [DxcSliderComponent]
                    },] }
        ];
        return DxcSliderModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-spinner/dxc-spinner.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSpinnerComponent = /** @class */ (function () {
        function DxcSpinnerComponent(utils) {
            this.utils = utils;
            this.type = "indeterminate";
            this.theme = "light";
            this.showValue = false;
            this.mode = "large";
            this.isLight = true;
            this.isDark = false;
            this.isOverlayed = false;
            this.isSmall = false;
            this.isLarge = true;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                showValue: false,
                mode: "large"
            });
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcSpinnerComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            if (this.value || this.value === 0) {
                if (this.value <= 100 && this.value >= 0) {
                    this.type = "determinate";
                }
                else {
                    if (this.value > 100) {
                        this.type = "determinate";
                        this.value = 100;
                    }
                    else if (this.value < 0) {
                        this.type = "determinate";
                        this.value = 0;
                    }
                    else {
                        this.value = undefined;
                        this.type = "indeterminate";
                    }
                }
            }
            else {
                this.type = "indeterminate";
            }
            if (this.mode === "overlay") {
                this.isOverlayed = true;
                this.isLarge = false;
                this.isSmall = false;
            }
            else if (this.mode === "small") {
                this.isOverlayed = false;
                this.isLarge = false;
                this.isSmall = true;
            }
            else if (this.mode === "large") {
                this.isOverlayed = false;
                this.isLarge = true;
                this.isSmall = false;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcSpinnerComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.value) {
                this.type = "determinate";
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSpinnerComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$j || (templateObject_1$j = __makeTemplateObject(["\n      ", "\n    "], ["\n      ", "\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcSpinnerComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-spinner",
                        template: "<div class=\"spinnerContainer\" [ngClass] = \"{'overlayed': mode === 'overlay', 'smaller': mode === 'small', 'larger': mode === 'large'}\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    *ngIf=\"mode === 'overlay'\"\r\n  ></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode!=='small'\" [ngClass]=\"{'notOverlayed': mode !== 'overlay'}\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{label}}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">{{ value }}%</p>\r\n  </div>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;width:100vw;display:flex;position:fixed;top:0;left:0;justify-content:center;align-items:center;z-index:312}:host .spinnerContainer{height:inherit;width:inherit;position:relative;display:flex;align-items:center;justify-content:center}:host .spinnerContainer .backOverlay{width:100vw;height:100vh;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);position:fixed;top:0;left:0}:host .spinnerContainer.overlayed{width:140px;height:140px}:host .spinnerContainer.notOverlayed{height:auto;width:auto;position:fixed;top:0;left:0;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep svg{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{position:absolute;margin:0 auto;display:block;width:110px;font-size:12px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{width:100%;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;text-align:center;text-transform:uppercase}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}", ":host.light .spinnerContainer .backOverlay{background-color:#000000b3}:host.light .spinnerContainer .labelsContainer{color:var(--white,#fff)}:host.light .spinnerContainer .labelsContainer.notOverlayed{color:var(--black,#000)}:host.light .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white,#fff)}:host.light .mat-progress-spinner.spinner ::ng-deep circle,:host.light .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow,#ffed00)}", ":host.dark .spinnerContainer .backOverlay{background-color:#000000B3}:host.dark .spinnerContainer .labelsContainer{color:var(--white,#fff)}:host.dark .spinnerContainer .labelsContainer.overlayed{color:var(--white,#fff)}:host.dark .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white,#fff)}:host.dark .mat-progress-spinner.spinner ::ng-deep circle,:host.dark .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow,#ffed00)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSpinnerComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcSpinnerComponent.propDecorators = {
            theme: [{ type: core.Input }],
            value: [{ type: core.Input }],
            label: [{ type: core.Input }],
            showValue: [{ type: core.Input }],
            overlay: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }],
            isOverlayed: [{ type: core.HostBinding, args: ["class.overlay",] }],
            isSmall: [{ type: core.HostBinding, args: ["class.small",] }],
            isLarge: [{ type: core.HostBinding, args: ["class.large",] }]
        };
        return DxcSpinnerComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcSpinnerComponent.prototype.type;
        /** @type {?} */
        DxcSpinnerComponent.prototype.theme;
        /** @type {?} */
        DxcSpinnerComponent.prototype.value;
        /** @type {?} */
        DxcSpinnerComponent.prototype.label;
        /** @type {?} */
        DxcSpinnerComponent.prototype.showValue;
        /** @type {?} */
        DxcSpinnerComponent.prototype.overlay;
        /** @type {?} */
        DxcSpinnerComponent.prototype.mode;
        /** @type {?} */
        DxcSpinnerComponent.prototype.margin;
        /** @type {?} */
        DxcSpinnerComponent.prototype.className;
        /** @type {?} */
        DxcSpinnerComponent.prototype.isLight;
        /** @type {?} */
        DxcSpinnerComponent.prototype.isDark;
        /** @type {?} */
        DxcSpinnerComponent.prototype.isOverlayed;
        /** @type {?} */
        DxcSpinnerComponent.prototype.isSmall;
        /** @type {?} */
        DxcSpinnerComponent.prototype.isLarge;
        /** @type {?} */
        DxcSpinnerComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcSpinnerComponent.prototype.utils;
    }
    var templateObject_1$j;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-spinner/dxc-spinner.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSpinnerModule = /** @class */ (function () {
        function DxcSpinnerModule() {
        }
        DxcSpinnerModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcSpinnerComponent],
                        imports: [
                            common.CommonModule,
                            material.MatProgressSpinnerModule,
                            material.MatIconModule
                        ],
                        exports: [DxcSpinnerComponent]
                    },] }
        ];
        return DxcSpinnerModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-switch/dxc-switch.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSwitchComponent = /** @class */ (function () {
        function DxcSwitchComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                value: null,
                theme: "light",
                checked: false,
                disabled: false,
                disableRipple: false,
                required: false,
                label: null,
                name: null,
                id: null,
                labelPosition: "before",
                margin: null,
                size: "fitContent"
            });
            this.sizes = {
                small: "60px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.onChange = new core.EventEmitter();
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcSwitchComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.renderedChecked = this.checked;
            this.labelPosition === "after" ? "after" : "before";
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcSwitchComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedChecked = this.checked;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcSwitchComponent.prototype.onChangeHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onChange.emit($event.checked);
            if (this.checked === undefined || this.checked === null) {
                this.renderedChecked = $event.checked;
            }
            else {
                $event.checked = this.renderedChecked;
                $event.source._checked = this.renderedChecked;
                $event.source._inputElement.nativeElement.checked = this.renderedChecked;
            }
        };
        /**
         * @param {?} margin
         * @param {?} size
         * @return {?}
         */
        DxcSwitchComponent.prototype.calculateWidth = /**
         * @param {?} margin
         * @param {?} size
         * @return {?}
         */
        function (margin, size) {
            if (size === "fillParent") {
                return emotion.css(templateObject_1$k || (templateObject_1$k = __makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), this.sizes[size]);
            }
            return emotion.css(templateObject_2$g || (templateObject_2$g = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[size]);
        };
        /**
         * @param {?} labelPosition
         * @return {?}
         */
        DxcSwitchComponent.prototype.setTextAlign = /**
         * @param {?} labelPosition
         * @return {?}
         */
        function (labelPosition) {
            if (labelPosition === "before") {
                return emotion.css(templateObject_3$f || (templateObject_3$f = __makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSwitchComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_4$b || (templateObject_4$b = __makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          background-color: #66666666;\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "], ["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          background-color: #66666666;\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setTextAlign(inputs.labelPosition));
        };
        DxcSwitchComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-switch",
                        template: "<mat-slide-toggle\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChangeHandler($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed,#d0011b)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey,#666);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black,#000)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey,#d9d9d9)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed,#ff6161)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow,#ffed00);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white,#fff);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white,#fff)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSwitchComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcSwitchComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }],
            checked: [{ type: core.Input }],
            value: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            label: [{ type: core.Input }],
            name: [{ type: core.Input }],
            id: [{ type: core.Input }],
            labelPosition: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onChange: [{ type: core.Output }]
        };
        return DxcSwitchComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcSwitchComponent.prototype.className;
        /** @type {?} */
        DxcSwitchComponent.prototype.isLight;
        /** @type {?} */
        DxcSwitchComponent.prototype.isDark;
        /** @type {?} */
        DxcSwitchComponent.prototype.checked;
        /** @type {?} */
        DxcSwitchComponent.prototype.value;
        /** @type {?} */
        DxcSwitchComponent.prototype.theme;
        /** @type {?} */
        DxcSwitchComponent.prototype.disableRipple;
        /** @type {?} */
        DxcSwitchComponent.prototype.disabled;
        /** @type {?} */
        DxcSwitchComponent.prototype.required;
        /** @type {?} */
        DxcSwitchComponent.prototype.label;
        /** @type {?} */
        DxcSwitchComponent.prototype.name;
        /** @type {?} */
        DxcSwitchComponent.prototype.id;
        /** @type {?} */
        DxcSwitchComponent.prototype.labelPosition;
        /** @type {?} */
        DxcSwitchComponent.prototype.margin;
        /** @type {?} */
        DxcSwitchComponent.prototype.size;
        /** @type {?} */
        DxcSwitchComponent.prototype.onChange;
        /** @type {?} */
        DxcSwitchComponent.prototype.renderedChecked;
        /** @type {?} */
        DxcSwitchComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcSwitchComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcSwitchComponent.prototype.utils;
    }
    var templateObject_1$k, templateObject_2$g, templateObject_3$f, templateObject_4$b;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-switch/dxc-switch.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSwitchModule = /** @class */ (function () {
        function DxcSwitchModule() {
        }
        DxcSwitchModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcSwitchComponent],
                        imports: [
                            common.CommonModule,
                            material.MatSlideToggleModule,
                            forms.FormsModule
                        ],
                        exports: [DxcSwitchComponent]
                    },] }
        ];
        return DxcSwitchModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tabs/dxc-tab/dxc-tab.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTabComponent = /** @class */ (function () {
        function DxcTabComponent(cdRef) {
            this.cdRef = cdRef;
            this.theme = "light";
            this.disabled = false;
            this.onClick = new core.EventEmitter();
            this.showDotIndicator = false;
        }
        /**
         * @return {?}
         */
        DxcTabComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            this.getLabelClass();
            if (this.matTab) {
                this.matTab.disabled = this.disabled;
                this.cdRef.detectChanges();
            }
        };
        /**
         * @return {?}
         */
        DxcTabComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.matTab.disabled = this.disabled;
        };
        /**
         * @return {?}
         */
        DxcTabComponent.prototype.onClickHandler = /**
         * @return {?}
         */
        function () {
            this.onClick.emit(this.id);
        };
        /**
         * @return {?}
         */
        DxcTabComponent.prototype.getLabelClass = /**
         * @return {?}
         */
        function () {
            if (this.iconSrc && this.label) {
                this.labelClass = "icon-text";
            }
            else if (!this.iconSrc) {
                this.labelClass = "only-text";
            }
            else {
                this.labelClass = "only-icon";
            }
        };
        DxcTabComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-tab",
                        template: "<mat-tab [disabled]=\"disabled\">\r\n  <ng-template mat-tab-label>\r\n    <div [ngClass]=\"labelClass\" (click)=\"onClickHandler()\">\r\n      <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n      <div class=\"dxc-tab-label\">\r\n        <span>{{ label }}</span>\r\n      </div>\r\n    </div>\r\n  </ng-template>\r\n  <ng-content></ng-content>\r\n</mat-tab>\r\n"
                    }] }
        ];
        /** @nocollapse */
        DxcTabComponent.ctorParameters = function () { return [
            { type: core.ChangeDetectorRef }
        ]; };
        DxcTabComponent.propDecorators = {
            label: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            id: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            matTab: [{ type: core.ViewChild, args: [material.MatTab, { static: false },] }]
        };
        return DxcTabComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTabComponent.prototype.label;
        /** @type {?} */
        DxcTabComponent.prototype.theme;
        /** @type {?} */
        DxcTabComponent.prototype.iconSrc;
        /** @type {?} */
        DxcTabComponent.prototype.disabled;
        /** @type {?} */
        DxcTabComponent.prototype.id;
        /** @type {?} */
        DxcTabComponent.prototype.onClick;
        /** @type {?} */
        DxcTabComponent.prototype.showDotIndicator;
        /** @type {?} */
        DxcTabComponent.prototype.labelClass;
        /** @type {?} */
        DxcTabComponent.prototype.matTab;
        /**
         * @type {?}
         * @private
         */
        DxcTabComponent.prototype.cdRef;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tabs/dxc-tabs.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTabsComponent = /** @class */ (function () {
        function DxcTabsComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.allTabWithLabelAndIcon = false;
            //Default values
            this.mode = "filled";
            this.theme = "light";
            this.disableRipple = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "filled",
                theme: "light",
                disableRipple: false,
                margin: null
            });
        }
        Object.defineProperty(DxcTabsComponent.prototype, "activeTabIndex", {
            get: /**
             * @return {?}
             */
            function () { return this._activeTabIndex; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._activeTabIndex = coercion.coerceNumberProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcTabsComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.renderedActiveTabIndex = this.activeTabIndex;
            if (this.tabs && this.tabs.length > 0) {
                this.generateTabs();
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcTabsComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedActiveTabIndex = this.activeTabIndex;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcTabsComponent.prototype.onSelectedTabChangeHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.setActiveTab();
        };
        /**
         * @return {?}
         */
        DxcTabsComponent.prototype.setActiveTab = /**
         * @return {?}
         */
        function () {
            if (this.activeTabIndex) {
                this.tabGroup.selectedIndex = this.renderedActiveTabIndex;
            }
        };
        /**
         * @return {?}
         */
        DxcTabsComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.generateTabs();
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @private
         * @return {?}
         */
        DxcTabsComponent.prototype.generateTabs = /**
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            /** @type {?} */
            var matTabsFromQueryList = this.tabs.map((/**
             * @param {?} tab
             * @param {?} index
             * @return {?}
             */
            function (tab, index) {
                if (tab.label && tab.iconSrc) {
                    _this.allTabWithLabelAndIcon = true;
                }
                tab.id = index;
                return tab.matTab;
            }));
            /** @type {?} */
            var list = new core.QueryList();
            list.reset([matTabsFromQueryList]);
            this.tabGroup._tabs = list;
            this.setActiveTab();
            this.tabGroup.ngAfterContentInit();
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcTabsComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$l || (templateObject_1$l = __makeTemplateObject(["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "], ["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcTabsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-tabs",
                        template: "<mat-tab-group\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [selectedIndex]=\"renderedActiveTabIndex\"\r\n  (selectedTabChange)=\"onSelectedTabChangeHandler($event)\"\r\n  >\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                        providers: [CssUtils],
                        styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:flex;flex-direction:column;align-items:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:flex;flex-direction:column;align-items:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black,#000);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey,#d9d9d9) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey,#666);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey,#d9d9d9)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black,#000)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white,#fff)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white,#fff)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black,#000);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey,#666) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey,#666) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey,#666)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcTabsComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcTabsComponent.propDecorators = {
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }],
            allTabWithLabelAndIcon: [{ type: core.HostBinding, args: ["class.label-icons",] }],
            mode: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            activeTabIndex: [{ type: core.Input }],
            tabGroup: [{ type: core.ViewChild, args: [material.MatTabGroup, { static: true },] }],
            tabs: [{ type: core.ContentChildren, args: [DxcTabComponent,] }]
        };
        return DxcTabsComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTabsComponent.prototype.className;
        /** @type {?} */
        DxcTabsComponent.prototype.isLight;
        /** @type {?} */
        DxcTabsComponent.prototype.isDark;
        /** @type {?} */
        DxcTabsComponent.prototype.allTabWithLabelAndIcon;
        /** @type {?} */
        DxcTabsComponent.prototype.mode;
        /** @type {?} */
        DxcTabsComponent.prototype.theme;
        /** @type {?} */
        DxcTabsComponent.prototype.disableRipple;
        /** @type {?} */
        DxcTabsComponent.prototype.margin;
        /**
         * @type {?}
         * @private
         */
        DxcTabsComponent.prototype._activeTabIndex;
        /** @type {?} */
        DxcTabsComponent.prototype.renderedActiveTabIndex;
        /** @type {?} */
        DxcTabsComponent.prototype.tabGroup;
        /**
         * @type {?}
         * @protected
         */
        DxcTabsComponent.prototype.tabs;
        /** @type {?} */
        DxcTabsComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcTabsComponent.prototype.utils;
    }
    var templateObject_1$l;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tabs/dxc-tabs.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTabsModule = /** @class */ (function () {
        function DxcTabsModule() {
        }
        DxcTabsModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcTabsComponent, DxcTabComponent],
                        imports: [
                            common.CommonModule,
                            material.MatInputModule,
                            material.MatTabsModule,
                            material.MatFormFieldModule,
                            forms.FormsModule
                        ],
                        exports: [DxcTabsComponent, DxcTabComponent],
                        entryComponents: [material.MatTab, material.MatTabGroup]
                    },] }
        ];
        return DxcTabsModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-toggle/dxc-toggle.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcToggleComponent = /** @class */ (function () {
        function DxcToggleComponent(utils) {
            this.utils = utils;
            this.disabled = false;
            this.disableRipple = false;
            this.iconPosition = "before";
            this.isLight = true;
            this.isDark = false;
            this.onClick = new core.EventEmitter();
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "basic",
                theme: "light",
                disabled: false,
                disableRipple: false,
                label: "",
                iconSrc: "",
                iconPosition: "before",
                selected: false
            });
            this.sizes = {
                small: "42px",
                medium: "120px",
                large: "240px",
                fillParent: "100%",
                fitContent: "unset"
            };
        }
        /**
         * @return {?}
         */
        DxcToggleComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.renderedSelected = this.selected;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcToggleComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            this.iconPosition === "after" ? "after" : "before";
            this.renderedSelected = this.selected;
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcToggleComponent.prototype.onClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onClick.emit($event.source._checked);
            if (this.selected === undefined || this.selected === null) {
                this.renderedSelected = $event.source._checked;
            }
            else {
                $event.source._checked = this.renderedSelected;
            }
        };
        /**
         * @param {?} size
         * @return {?}
         */
        DxcToggleComponent.prototype.setPadding = /**
         * @param {?} size
         * @return {?}
         */
        function (size) {
            if (size === "small") {
                return emotion.css(templateObject_1$m || (templateObject_1$m = __makeTemplateObject(["\n        padding: 11px;\n      "], ["\n        padding: 11px;\n      "])));
            }
            return emotion.css(templateObject_2$h || (templateObject_2$h = __makeTemplateObject(["\n      padding: 12px 30px;\n    "], ["\n      padding: 12px 30px;\n    "])));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcToggleComponent.prototype.calculateWidth = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            if (inputs.size === "fillParent") {
                return this.utils.calculateWidth(this.sizes, inputs);
            }
            return emotion.css(templateObject_3$g || (templateObject_3$g = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcToggleComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_4$c || (templateObject_4$c = __makeTemplateObject(["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ", ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "], ["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ",
                ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.setPadding(inputs.size), this.setPadding(inputs.size), inputs.iconPosition === "after"
                ? "row-reverse"
                : "row");
        };
        DxcToggleComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-toggle",
                        template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  [checked]=\"renderedSelected\"\r\n  (change)=\"onClickHandler($event)\"\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                        providers: [CssUtils],
                        styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack,lightBlack);color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white,#fff);border-color:var(--white,#fff)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcToggleComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcToggleComponent.propDecorators = {
            mode: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            label: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            selected: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            onClick: [{ type: core.Output }]
        };
        return DxcToggleComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcToggleComponent.prototype.mode;
        /** @type {?} */
        DxcToggleComponent.prototype.theme;
        /** @type {?} */
        DxcToggleComponent.prototype.disabled;
        /** @type {?} */
        DxcToggleComponent.prototype.disableRipple;
        /** @type {?} */
        DxcToggleComponent.prototype.label;
        /** @type {?} */
        DxcToggleComponent.prototype.iconSrc;
        /** @type {?} */
        DxcToggleComponent.prototype.iconPosition;
        /** @type {?} */
        DxcToggleComponent.prototype.selected;
        /** @type {?} */
        DxcToggleComponent.prototype.margin;
        /** @type {?} */
        DxcToggleComponent.prototype.size;
        /** @type {?} */
        DxcToggleComponent.prototype.className;
        /** @type {?} */
        DxcToggleComponent.prototype.isLight;
        /** @type {?} */
        DxcToggleComponent.prototype.isDark;
        /** @type {?} */
        DxcToggleComponent.prototype.onClick;
        /** @type {?} */
        DxcToggleComponent.prototype.renderedSelected;
        /** @type {?} */
        DxcToggleComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcToggleComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcToggleComponent.prototype.utils;
    }
    var templateObject_1$m, templateObject_2$h, templateObject_3$g, templateObject_4$c;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-toggle/dxc-toggle.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCToggleModule = /** @class */ (function () {
        function DXCToggleModule() {
        }
        DXCToggleModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcToggleComponent],
                        imports: [
                            common.CommonModule,
                            material.MatButtonToggleModule
                        ],
                        exports: [DxcToggleComponent]
                    },] }
        ];
        return DXCToggleModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-upload.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcUploadComponent = /** @class */ (function () {
        function DxcUploadComponent() {
            this.files = [];
            this.uploadedFiles = [];
            this.newFile = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () { };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () { };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcUploadComponent.prototype.addFiles = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            var _this = this;
            /** @type {?} */
            var aux = this;
            Array.from($event).forEach((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                _this.getPreview(file);
            }));
        };
        /**
         * @param {?} file
         * @return {?}
         */
        DxcUploadComponent.prototype.getPreview = /**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            var _this = this;
            /** @type {?} */
            var reader = new FileReader();
            reader.readAsDataURL(file);
            reader.onload = (/**
             * @param {?} event
             * @return {?}
             */
            function (event) {
                if (!file.type.includes("image") || file.type.includes("image/svg")) {
                    /** @type {?} */
                    var fileToPush = {};
                    fileToPush["status"] = "pending";
                    fileToPush["fileData"] = file;
                    fileToPush["image"] = null;
                    _this.files.push(fileToPush);
                }
                else {
                    /** @type {?} */
                    var fileToPush = {};
                    fileToPush["status"] = "pending";
                    fileToPush["fileData"] = file;
                    fileToPush["image"] = event.target["result"];
                    _this.files.push(fileToPush);
                }
            });
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.getFilesToUpload = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var aux = this;
            return this.files
                .filter((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                return file.status === "pending";
            }))
                .map((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                /** @type {?} */
                var fileInfo = {};
                fileInfo["name"] = file.fileData.name;
                fileInfo["format"] = file.fileData.type;
                fileInfo["image"] = file.image;
                fileInfo["removeFile"] = (/**
                 * @return {?}
                 */
                function () {
                    /** @type {?} */
                    var index = aux.files.indexOf(file, 0);
                    if (index > -1) {
                        aux.files.splice(index, 1);
                    }
                });
                return fileInfo;
            }));
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.getUploadedFiles = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var aux = this;
            this.uploadedFiles = this.files
                .filter((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                return file.status !== "pending";
            }))
                .map((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                /** @type {?} */
                var fileInfo = {};
                fileInfo["name"] = file.fileData.name;
                fileInfo["format"] = file.fileData.type;
                fileInfo["status"] = file.status;
                fileInfo["errorMessage"] = file.errorMessage;
                return fileInfo;
            }));
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.getSuccessfullyUploadedFiles = /**
         * @return {?}
         */
        function () {
            return this.files.filter((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                return file.status === "success";
            })).length;
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.toUploadVisibility = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var pending = this.files.filter((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                return file.status === "pending";
            }));
            if (pending.length === 0) {
                return true;
            }
            else {
                return false;
            }
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.uploadedVisibility = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var pending = this.files.filter((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                return file.status !== "pending";
            }));
            if (pending.length === 0) {
                return false;
            }
            else {
                return true;
            }
        };
        /**
         * @return {?}
         */
        DxcUploadComponent.prototype.handleUpload = /**
         * @return {?}
         */
        function () {
            var _this = this;
            /** @type {?} */
            var aux = this;
            this.files.forEach((/**
             * @param {?} file
             * @return {?}
             */
            function (file) {
                if (file.status === "pending") {
                    file.status = "processing";
                    _this.uploadCallback(file)
                        .then((/**
                     * @return {?}
                     */
                    function () {
                        file.status = "success";
                        aux.getUploadedFiles();
                    }))
                        .catch((/**
                     * @param {?} err
                     * @return {?}
                     */
                    function (err) {
                        file.status = "error";
                        file.errorMessage = err;
                        aux.getUploadedFiles();
                    }))
                        .finally();
                    _this.getUploadedFiles();
                }
            }));
        };
        DxcUploadComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-upload",
                        template: "<dxc-transactions\r\n  *ngIf=\"uploadedVisibility()\"\r\n  [successfulCount]=\"getSuccessfullyUploadedFiles()\"\r\n  [filesSummary]=\"uploadedFiles\"\r\n></dxc-transactions>\r\n<dxc-drag-and-drop\r\n  *ngIf=\"toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n></dxc-drag-and-drop>\r\n<dxc-files-to-upload\r\n  data-testid=\"filesToUpload\"\r\n  *ngIf=\"!toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  [filesToUpload]=\"getFilesToUpload()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n  (upload)=\"handleUpload()\"\r\n></dxc-files-to-upload>\r\n",
                        styles: [":host{box-shadow:0 3px 6px #00000029;width:100%;border-radius:4px;height:400px;display:flex}"]
                    }] }
        ];
        DxcUploadComponent.propDecorators = {
            uploadCallback: [{ type: core.Input }]
        };
        return DxcUploadComponent;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        DxcUploadComponent.prototype.files;
        /** @type {?} */
        DxcUploadComponent.prototype.uploadedFiles;
        /** @type {?} */
        DxcUploadComponent.prototype.newFile;
        /** @type {?} */
        DxcUploadComponent.prototype.uploadCallback;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-drag-and-drop/dxc-drag-and-drop.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcDragAndDropComponent = /** @class */ (function () {
        function DxcDragAndDropComponent() {
            this.hoveringWithFile = false;
            this.onAddFile = new core.EventEmitter();
            this.summaryVisible = false;
            this.reduced = false;
        }
        /**
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () { };
        /**
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            this.reduced = this.summaryVisible;
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.dragOver = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.hoveringWithFile = true;
            event.preventDefault();
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.dragLeave = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.hoveringWithFile = false;
            event.preventDefault();
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.drop = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.hoveringWithFile = false;
            this.onAddFile.emit(event.dataTransfer.files);
            event.preventDefault();
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcDragAndDropComponent.prototype.onFileInput = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.onAddFile.emit(event.target.files);
        };
        DxcDragAndDropComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-drag-and-drop",
                        template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      data-testid=\"fileInput\"\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                        styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:flex;flex-direction:column;align-items:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey,#666);margin-bottom:20px}"]
                    }] }
        ];
        DxcDragAndDropComponent.propDecorators = {
            onAddFile: [{ type: core.Output }],
            summaryVisible: [{ type: core.Input }],
            reduced: [{ type: core.HostBinding, args: ['class.reduced',] }]
        };
        return DxcDragAndDropComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcDragAndDropComponent.prototype.hoveringWithFile;
        /** @type {?} */
        DxcDragAndDropComponent.prototype.onAddFile;
        /** @type {?} */
        DxcDragAndDropComponent.prototype.summaryVisible;
        /** @type {?} */
        DxcDragAndDropComponent.prototype.reduced;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-to-upload.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcFilesToUploadComponent = /** @class */ (function () {
        function DxcFilesToUploadComponent() {
            this.onAddFile = new core.EventEmitter();
            this.upload = new core.EventEmitter();
            this.summaryVisible = false;
            this.reduced = false;
            this.overlay = false;
        }
        /**
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            this.reduced = this.summaryVisible;
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.dragOver = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            event.preventDefault();
            event.stopPropagation();
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.dragLeave = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            event.preventDefault();
            event.stopPropagation();
            this.overlay = false;
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.addFiles = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.onAddFile.emit(event);
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.drop = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.onAddFile.emit(event.dataTransfer.files);
            event.preventDefault();
            this.overlay = false;
        };
        /**
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.showOverlay = /**
         * @return {?}
         */
        function () {
            this.overlay = true;
        };
        /**
         * @return {?}
         */
        DxcFilesToUploadComponent.prototype.handleUploadEvent = /**
         * @return {?}
         */
        function () {
            this.upload.emit("upload");
        };
        DxcFilesToUploadComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-files-to-upload",
                        template: "<div\r\n  *ngIf=\"overlay\"\r\n  class=\"dropOverlay\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n></div>\r\n<dxc-files-preview [ngClass]=\"[summaryVisible === true ? 'summaryVisible': '']\" *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" [filesList]=\"filesToUpload\"></dxc-files-preview>\r\n<dxc-upload-buttons *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" (onAddFile)=\"addFiles($event)\" (upload)=\"handleUploadEvent()\"></dxc-upload-buttons>\r\n",
                        styles: [":host{display:block;max-width:inherit;width:100%;height:400px}:host.reduced{max-width:65%}:host .dropOverlay{background-color:transparent;width:100%;height:400px;z-index:100;position:fixed}"]
                    }] }
        ];
        DxcFilesToUploadComponent.propDecorators = {
            filesToUpload: [{ type: core.Input }],
            onAddFile: [{ type: core.Output }],
            upload: [{ type: core.Output }],
            summaryVisible: [{ type: core.Input }],
            reduced: [{ type: core.HostBinding, args: ['class.reduced',] }]
        };
        return DxcFilesToUploadComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.filesToUpload;
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.onAddFile;
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.upload;
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.summaryVisible;
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.reduced;
        /** @type {?} */
        DxcFilesToUploadComponent.prototype.overlay;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-preview/dxc-files-preview.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcFilesPreviewComponent = /** @class */ (function () {
        function DxcFilesPreviewComponent() {
            this.showOverlay = new core.EventEmitter();
        }
        /**
         * @return {?}
         */
        DxcFilesPreviewComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () { };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcFilesPreviewComponent.prototype.dragEnter = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            event.preventDefault();
            event.stopPropagation();
            this.showOverlay.emit(true);
        };
        DxcFilesPreviewComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-files-preview",
                        template: "<div class=\"previewContainer\" (dragenter)=\"dragEnter($event)\">\r\n  <div *ngFor=\"let file of filesList\">\r\n    <dxc-file-preview\r\n      [file]=\"file\"\r\n    ></dxc-file-preview>\r\n  </div>\r\n</div>\r\n",
                        styles: [":host{display:block;width:inherit;height:calc(400px - 73px)}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .previewContainer{overflow-y:auto;display:block;padding:20px;height:287px}"]
                    }] }
        ];
        DxcFilesPreviewComponent.propDecorators = {
            showOverlay: [{ type: core.Output }],
            filesList: [{ type: core.Input }]
        };
        return DxcFilesPreviewComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcFilesPreviewComponent.prototype.showOverlay;
        /** @type {?} */
        DxcFilesPreviewComponent.prototype.filesList;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-preview/dxc-file-preview/dxc-file-preview.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcFilePreviewComponent = /** @class */ (function () {
        function DxcFilePreviewComponent() {
            this.fileFormat = "default";
        }
        /**
         * @return {?}
         */
        DxcFilePreviewComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            if (this.file.format.includes("image")) {
                this.fileFormat = "image";
            }
            else if (this.file.format.includes("video")) {
                this.fileFormat = "video";
            }
            else if (this.file.format.includes("audio")) {
                this.fileFormat = "audio";
            }
        };
        /**
         * @return {?}
         */
        DxcFilePreviewComponent.prototype.onCloseHandler = /**
         * @return {?}
         */
        function () {
            this.file.removeFile();
        };
        DxcFilePreviewComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-file-preview",
                        template: "<div class=\"info\">\r\n  <div class=\"previewImage\" *ngIf=\"!file.image\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'default'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M14 2H6c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6zM6 20V4h7v5h5v11H6z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'image'\"\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'video'\"\r\n    >\r\n      <path\r\n        d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'audio'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n  <img class=\"previewImage\" *ngIf=\"file.image\" [src]=\"file.image\" />\r\n  <div class=\"labels\">\r\n    <label class=\"fileName\">{{ file.name }}</label>\r\n    <label class=\"fileFormat\">{{ file.format }}</label>\r\n  </div>\r\n</div>\r\n\r\n<div class=\"removeIcon\" (click)=\"onCloseHandler()\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"41\"\r\n    height=\"41\"\r\n    viewBox=\"0 0 24 24\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n",
                        styles: [":host{padding:25px 60px 25px 40px;display:flex;justify-content:space-between;border-bottom:1px solid var(--lightGrey,#d9d9d9)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite,#eee)}:host:hover .removeIcon{display:flex;align-items:center;cursor:pointer}:host .info{display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:flex;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:flex;flex-direction:column;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
                    }] }
        ];
        DxcFilePreviewComponent.propDecorators = {
            file: [{ type: core.Input }]
        };
        return DxcFilePreviewComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcFilePreviewComponent.prototype.file;
        /** @type {?} */
        DxcFilePreviewComponent.prototype.fileFormat;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-upload-buttons/dxc-upload-buttons.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcUploadButtonsComponent = /** @class */ (function () {
        function DxcUploadButtonsComponent() {
            this.onAddFile = new core.EventEmitter();
            this.upload = new core.EventEmitter();
            this.showOverlay = new core.EventEmitter();
            this.margins = { right: "medium" };
        }
        /**
         * @return {?}
         */
        DxcUploadButtonsComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () { };
        /**
         * @return {?}
         */
        DxcUploadButtonsComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () { };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcUploadButtonsComponent.prototype.onFileInput = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.onAddFile.emit(event.target.files);
        };
        /**
         * @return {?}
         */
        DxcUploadButtonsComponent.prototype.onUploadHandler = /**
         * @return {?}
         */
        function () {
            this.upload.emit("upload");
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcUploadButtonsComponent.prototype.dragEnter = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            event.preventDefault();
            event.stopPropagation();
            this.showOverlay.emit(true);
        };
        DxcUploadButtonsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-upload-buttons",
                        template: "<div class=\"uploadButtons\" (dragenter)=\"dragEnter($event)\">\r\n  <div class=\"dragAndDropLabel\">\r\n      <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"24\"\r\n      height=\"24\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=#666666\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M3 13h2v-2H3v2zm0 4h2v-2H3v2zm2 4v-2H3c0 1.1.89 2 2 2zM3 9h2V7H3v2zm12 12h2v-2h-2v2zm4-18H9c-1.11 0-2 .9-2 2v10c0 1.1.89 2 2 2h10c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 12H9V5h10v10zm-8 6h2v-2h-2v2zm-4 0h2v-2H7v2z\"\r\n      />\r\n    </svg>\r\n    <label class=\"dragAreaLabel\">Drag and drop</label>\r\n  </div>\r\n  <dxc-button\r\n    (onClick)=\"fileInput.click()\"\r\n    mode=\"flat\"\r\n    label=\"Choose File\"\r\n  ></dxc-button>\r\n  <input\r\n    #fileInput\r\n    type=\"file\"\r\n    multiple=\"true\"\r\n    (change)=\"onFileInput($event)\"\r\n    style=\"display:none;\"\r\n  />\r\n  <dxc-button\r\n    (onClick)=\"onUploadHandler()\"\r\n    mode=\"rise\"\r\n    label=\"Upload\"\r\n    [margin]=\"margins\"\r\n    iconSrc=\"../../../assets/cloud_upload-24px.svg\"\r\n  ></dxc-button>\r\n</div>\r\n",
                        styles: [":host{display:block}:host .dragAndDropLabel{display:flex;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey,#666)}:host .uploadButtons{display:flex;align-items:center;justify-content:flex-end}"]
                    }] }
        ];
        DxcUploadButtonsComponent.propDecorators = {
            onAddFile: [{ type: core.Output }],
            upload: [{ type: core.Output }],
            showOverlay: [{ type: core.Output }]
        };
        return DxcUploadButtonsComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcUploadButtonsComponent.prototype.onAddFile;
        /** @type {?} */
        DxcUploadButtonsComponent.prototype.upload;
        /** @type {?} */
        DxcUploadButtonsComponent.prototype.showOverlay;
        /** @type {?} */
        DxcUploadButtonsComponent.prototype.margins;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-transactions/dxc-transactions.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTransactionsComponent = /** @class */ (function () {
        function DxcTransactionsComponent() {
            this.filesSummary = [];
        }
        /**
         * @return {?}
         */
        DxcTransactionsComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () { };
        /**
         * @return {?}
         */
        DxcTransactionsComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () { };
        DxcTransactionsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-transactions",
                        template: "<div class=\"header\">\r\n  <span class=\"uploadedLabel\">Files uploaded</span>\r\n  <span class=\"successCount\"\r\n    ><span>{{ successfulCount }}</span> documents uploaded in total</span\r\n  >\r\n</div>\r\n<div *ngFor=\"let file of filesSummary; index as i\" class=\"filesSummary\">\r\n  <dxc-transaction  matTooltip=\"{{file.errorMessage}}\" [file]=\"file\" id=\"i\"></dxc-transaction>\r\n</div>\r\n",
                        styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:flex;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey,#666)}:host .header .successCount span{font-weight:700}"]
                    }] }
        ];
        DxcTransactionsComponent.propDecorators = {
            filesSummary: [{ type: core.Input }],
            successfulCount: [{ type: core.Input }]
        };
        return DxcTransactionsComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTransactionsComponent.prototype.filesSummary;
        /** @type {?} */
        DxcTransactionsComponent.prototype.successfulCount;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-transactions/dxc-transaction/dxc-transaction.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTransactionComponent = /** @class */ (function () {
        function DxcTransactionComponent() {
            this.fileFormat = "default";
        }
        /**
         * @return {?}
         */
        DxcTransactionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            if (this.file.format.includes("image")) {
                this.fileFormat = "image";
            }
            else if (this.file.format.includes("video")) {
                this.fileFormat = "video";
            }
            else if (this.file.format.includes("audio")) {
                this.fileFormat = "audio";
            }
        };
        /**
         * @return {?}
         */
        DxcTransactionComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () { };
        DxcTransactionComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-transaction",
                        template: "<div class=\"previewIcon\" [ngClass]=\"{ errorIcon: file.status == 'error' }\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'default'\"\r\n  >\r\n    <path\r\n      d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'image'\"\r\n  >\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    <path\r\n      d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n    />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'video'\"\r\n  >\r\n    <path\r\n      d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'audio'\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n    <path\r\n      d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n    />\r\n  </svg>\r\n</div>\r\n<span [ngClass]=\"{ errorLabel: file.status == 'error' }\" class=\"fileName\">{{\r\n  file.name\r\n}}</span>\r\n<dxc-spinner\r\n  class=\"fileStatus\"\r\n  *ngIf=\"file.status == 'processing'\"\r\n  [mode]=\"'small'\"\r\n></dxc-spinner>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'error'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#D0011B\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'success'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#50B50F\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n    <path d=\"M9 16.2L4.8 12l-1.4 1.4L9 19 21 7l-1.4-1.4L9 16.2z\" />\r\n  </svg>\r\n</div>\r\n",
                        styles: [":host{display:flex;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:flex;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed,#d0011b)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed,#d0011b)}"]
                    }] }
        ];
        DxcTransactionComponent.propDecorators = {
            file: [{ type: core.Input }]
        };
        return DxcTransactionComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTransactionComponent.prototype.file;
        /** @type {?} */
        DxcTransactionComponent.prototype.fileFormat;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-upload/dxc-upload.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCUploadModule = /** @class */ (function () {
        function DXCUploadModule() {
        }
        DXCUploadModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            DxcUploadComponent,
                            DxcDragAndDropComponent,
                            DxcFilePreviewComponent,
                            DxcFilesPreviewComponent,
                            DxcUploadButtonsComponent,
                            DxcFilesToUploadComponent,
                            DxcTransactionsComponent,
                            DxcTransactionComponent
                        ],
                        imports: [
                            common.CommonModule,
                            material.MatButtonModule,
                            material.MatTooltipModule,
                            DxcButtonModule,
                            DxcSpinnerModule,
                            animations.BrowserAnimationsModule,
                            material.MatProgressSpinnerModule
                        ],
                        exports: [
                            DxcUploadComponent,
                            DxcDragAndDropComponent,
                            DxcFilePreviewComponent,
                            DxcFilesPreviewComponent,
                            DxcUploadButtonsComponent,
                            DxcFilesToUploadComponent,
                            DxcTransactionsComponent,
                            DxcTransactionComponent
                        ]
                    },] }
        ];
        return DXCUploadModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTabbedSectionComponent = /** @class */ (function () {
        function DxcTabbedSectionComponent() {
            //input attributes
            this.tabsMode = "filled";
            this.tabsTheme = "light";
            this.tabChange = new events.EventEmitter();
            this.selectecTab = 0;
            this.TABS_HEIGHT = 54;
            this.offset = 0;
            this.defaultInputs = new rxjs.BehaviorSubject({
                tabsMode: "filled",
                tabsTheme: "light",
                disableTabsRipple: "false",
                stickAtPx: 0,
            });
            this.stickAtPx = 0;
            this.disableTabsRipple = false;
        }
        ;
        ;
        Object.defineProperty(DxcTabbedSectionComponent.prototype, "disableTabsRipple", {
            get: /**
             * @return {?}
             */
            function () { return this._disableTabsRipple; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._disableTabsRipple = coercion.coerceBooleanProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcTabbedSectionComponent.prototype, "stickAtPx", {
            get: /**
             * @return {?}
             */
            function () { return this._stickAtPx; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._stickAtPx = coercion.coerceNumberProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcTabbedSectionComponent.prototype, "sections", {
            get: /**
             * @return {?}
             */
            function () { return this._sections; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._sections = coercion.coerceArray(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
            this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
            this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
        };
        /**
         * @param {?} section
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.scroll = /**
         * @param {?} section
         * @return {?}
         */
        function (section) {
            /** @type {?} */
            var topOfElement = document.getElementById(section).offsetTop - 1;
            window.scroll({ top: topOfElement - this.offset + 10, behavior: "smooth" });
        };
        /**
         * @param {?} sectionId
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.onSectionChange = /**
         * @param {?} sectionId
         * @return {?}
         */
        function (sectionId) {
            if (sectionId !== undefined && sectionId !== null) {
                this.tabId = +sectionId;
            }
            else {
                this.tabId = 0;
            }
        };
        /**
         * @param {?} stickAtPx
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.calculateOffset = /**
         * @param {?} stickAtPx
         * @return {?}
         */
        function (stickAtPx) {
            this.offset = +stickAtPx + this.TABS_HEIGHT;
        };
        /**
         * @param {?} input
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.setStyledDxcSectionTabbedGroup = /**
         * @param {?} input
         * @return {?}
         */
        function (input) {
            return emotion.css(templateObject_3$h || (templateObject_3$h = __makeTemplateObject(["\n     #dxcTabbedSection .mat-tab-group {\n        ", ";\n      }"], ["\n     #dxcTabbedSection .mat-tab-group {\n        ",
                ";\n      }"])), input.stickAtPx ? emotion.css(templateObject_1$n || (templateObject_1$n = __makeTemplateObject(["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"], ["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"])), +input.stickAtPx) : emotion.css(templateObject_2$i || (templateObject_2$i = __makeTemplateObject(["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "], ["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "]))));
        };
        DxcTabbedSectionComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-tabbed-section',
                        template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\"\r\n        [activeTabIndex]=\"tabId\"\r\n        >\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        DxcTabbedSectionComponent.ctorParameters = function () { return []; };
        DxcTabbedSectionComponent.propDecorators = {
            tabsMode: [{ type: core.Input }],
            tabsTheme: [{ type: core.Input }],
            disableTabsRipple: [{ type: core.Input }],
            stickAtPx: [{ type: core.Input }],
            sections: [{ type: core.Input }],
            sectionTabGroup: [{ type: core.ViewChild, args: [DxcTabsComponent, { static: true },] }]
        };
        return DxcTabbedSectionComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.tabsMode;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.tabsTheme;
        /**
         * @type {?}
         * @private
         */
        DxcTabbedSectionComponent.prototype._disableTabsRipple;
        /**
         * @type {?}
         * @private
         */
        DxcTabbedSectionComponent.prototype._stickAtPx;
        /**
         * @type {?}
         * @private
         */
        DxcTabbedSectionComponent.prototype._sections;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.sectionTabGroup;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.tabChange;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.selectecTab;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.styledDxcSectionTabbedGroup;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.tabId;
        /**
         * @type {?}
         * @private
         */
        DxcTabbedSectionComponent.prototype.TABS_HEIGHT;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.offset;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.defaultInputs;
        /* Skipping unhandled member: ;*/
        /* Skipping unhandled member: ;*/
    }
    var templateObject_1$n, templateObject_2$i, templateObject_3$h;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTabbedSectionModule = /** @class */ (function () {
        function DxcTabbedSectionModule() {
        }
        DxcTabbedSectionModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            DxcTabbedSectionComponent
                        ],
                        imports: [
                            forms.ReactiveFormsModule,
                            forms.FormsModule,
                            common.CommonModule,
                            material.MatTabsModule,
                            material.MatIconModule,
                            ScrollSpyModule,
                            DxcTabsModule
                        ],
                        exports: [
                            DxcTabbedSectionComponent
                        ]
                    },] }
        ];
        return DxcTabbedSectionModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-paginator/dxc-paginator.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcPaginatorComponent = /** @class */ (function () {
        function DxcPaginatorComponent() {
            this.firstFunction = new core.EventEmitter();
            this.nextFunction = new core.EventEmitter();
            this.prevFunction = new core.EventEmitter();
            this.lastFunction = new core.EventEmitter();
            this.buttonMargin = { left: 'xxsmall', right: 'xxsmall' };
            this.firstImgSrc = "../../assets/previousPage.svg";
            this.prevImgSrc = "../../assets/previous.svg";
            this.nextImgSrc = "../../assets/next.svg";
            this.lastImgSrc = "../../assets/nextPage.svg";
            this.showFirst = false;
            this.showLast = false;
            this.showNext = false;
            this.showPrev = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                currentPage: 1,
                itemsPerPage: 5,
                totalItems: 1,
                paginationActions: 0,
            });
            this.currentPage = 1;
            this.itemsPerPage = 5;
            this.totalItems = 1;
        }
        Object.defineProperty(DxcPaginatorComponent.prototype, "currentPage", {
            get: /**
             * @return {?}
             */
            function () { return this._currentPage; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._currentPage = coercion.coerceNumberProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcPaginatorComponent.prototype, "itemsPerPage", {
            get: /**
             * @return {?}
             */
            function () { return this._itemsPerPage; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._itemsPerPage = coercion.coerceNumberProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcPaginatorComponent.prototype, "totalItems", {
            get: /**
             * @return {?}
             */
            function () { return this._totalItems; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._totalItems = coercion.coerceNumberProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcPaginatorComponent.prototype, "paginationActions", {
            get: /**
             * @return {?}
             */
            function () { return this._paginationActions; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._paginationActions = coercion.coerceArray(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DxcPaginatorComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.calculateInternalValues(this.defaultInputs.getValue());
            this.setButtonVisibility(this.paginationActions);
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcPaginatorComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.calculateInternalValues(this.defaultInputs.getValue());
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcPaginatorComponent.prototype.onFirstHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.firstFunction.emit(1);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcPaginatorComponent.prototype.onNextHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.nextFunction.emit(+this.currentPage + 1);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcPaginatorComponent.prototype.onPrevHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.prevFunction.emit(+this.currentPage - 1);
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcPaginatorComponent.prototype.onLastHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.lastFunction.emit(this.totalPages);
        };
        /**
         * @private
         * @param {?} paginationActions
         * @return {?}
         */
        DxcPaginatorComponent.prototype.setButtonVisibility = /**
         * @private
         * @param {?} paginationActions
         * @return {?}
         */
        function (paginationActions) {
            var _this = this;
            if (paginationActions) {
                paginationActions.forEach((/**
                 * @param {?} item
                 * @return {?}
                 */
                function (item) {
                    switch (item) {
                        case 'first':
                            _this.showFirst = true;
                            break;
                        case 'next':
                            _this.showNext = true;
                            break;
                        case 'prev':
                            _this.showPrev = true;
                            break;
                        case 'last':
                            _this.showLast = true;
                            break;
                    }
                    ;
                }));
            }
            else {
                this.showFirst = true;
                this.showNext = true;
                this.showPrev = true;
                this.showLast = true;
            }
        };
        /**
         * @private
         * @param {?} input
         * @return {?}
         */
        DxcPaginatorComponent.prototype.calculateInternalValues = /**
         * @private
         * @param {?} input
         * @return {?}
         */
        function (input) {
            this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
            this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
            this.minItemsPerPage = this.currentPageInternal === 1 ? this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
            this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
        };
        DxcPaginatorComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-paginator',
                        template: "<div class=\"paginator-container\">\r\n  <div class=\"labels-container\">\r\n    <span class=\"total-items-container\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <span>\r\n      Page: {{ currentPageInternal }} of {{ totalPages }}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                        styles: [".pagination{margin-top:20px;display:flex;flex-direction:row;justify-content:center;align-items:center}.paginator-container{display:flex;height:64px;background-color:#eee}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:flex;width:100%;justify-content:flex-end;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
                    }] }
        ];
        /** @nocollapse */
        DxcPaginatorComponent.ctorParameters = function () { return []; };
        DxcPaginatorComponent.propDecorators = {
            currentPage: [{ type: core.Input }],
            itemsPerPage: [{ type: core.Input }],
            totalItems: [{ type: core.Input }],
            paginationActions: [{ type: core.Input }],
            firstFunction: [{ type: core.Output }],
            nextFunction: [{ type: core.Output }],
            prevFunction: [{ type: core.Output }],
            lastFunction: [{ type: core.Output }]
        };
        return DxcPaginatorComponent;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        DxcPaginatorComponent.prototype._currentPage;
        /**
         * @type {?}
         * @private
         */
        DxcPaginatorComponent.prototype._itemsPerPage;
        /**
         * @type {?}
         * @private
         */
        DxcPaginatorComponent.prototype._totalItems;
        /**
         * @type {?}
         * @private
         */
        DxcPaginatorComponent.prototype._paginationActions;
        /** @type {?} */
        DxcPaginatorComponent.prototype.firstFunction;
        /** @type {?} */
        DxcPaginatorComponent.prototype.nextFunction;
        /** @type {?} */
        DxcPaginatorComponent.prototype.prevFunction;
        /** @type {?} */
        DxcPaginatorComponent.prototype.lastFunction;
        /** @type {?} */
        DxcPaginatorComponent.prototype.buttonMargin;
        /** @type {?} */
        DxcPaginatorComponent.prototype.firstImgSrc;
        /** @type {?} */
        DxcPaginatorComponent.prototype.prevImgSrc;
        /** @type {?} */
        DxcPaginatorComponent.prototype.nextImgSrc;
        /** @type {?} */
        DxcPaginatorComponent.prototype.lastImgSrc;
        /** @type {?} */
        DxcPaginatorComponent.prototype.totalPages;
        /** @type {?} */
        DxcPaginatorComponent.prototype.currentPageInternal;
        /** @type {?} */
        DxcPaginatorComponent.prototype.minItemsPerPage;
        /** @type {?} */
        DxcPaginatorComponent.prototype.maxItemsPerPage;
        /** @type {?} */
        DxcPaginatorComponent.prototype.showFirst;
        /** @type {?} */
        DxcPaginatorComponent.prototype.showLast;
        /** @type {?} */
        DxcPaginatorComponent.prototype.showNext;
        /** @type {?} */
        DxcPaginatorComponent.prototype.showPrev;
        /** @type {?} */
        DxcPaginatorComponent.prototype.defaultInputs;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-paginator/dxc-paginator.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcPaginatorModule = /** @class */ (function () {
        function DxcPaginatorModule() {
        }
        DxcPaginatorModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            DxcPaginatorComponent
                        ],
                        imports: [
                            common.CommonModule,
                            DxcButtonModule
                        ],
                        exports: [
                            DxcPaginatorComponent
                        ]
                    },] }
        ];
        return DxcPaginatorModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-wizard/dxc-wizard.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcWizardComponent = /** @class */ (function () {
        function DxcWizardComponent(utils) {
            this.utils = utils;
            this.onStepClick = new core.EventEmitter();
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "horizontal",
                theme: "light",
                currentStep: 0,
                margin: null,
                steps: null
            });
        }
        /**
         * @return {?}
         */
        DxcWizardComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcWizardComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            this.innerCurrentStep = this.currentStep || 0;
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} i
         * @return {?}
         */
        DxcWizardComponent.prototype.handleStepClick = /**
         * @param {?} i
         * @return {?}
         */
        function (i) {
            if (this.currentStep == null) {
                this.innerCurrentStep = i;
            }
            if (this.onStepClick) {
                this.onStepClick.emit(i);
            }
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcWizardComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$o || (templateObject_1$o = __makeTemplateObject(["\n        ", "\n        display: inline-flex;\n        flex-direction: ", ";\n        justify-content: center;\n        ", ";\n    "], ["\n        ", "\n        display: inline-flex;\n        flex-direction: ", ";\n        justify-content: center;\n        ", ";\n    "])), this.utils.getMargins(inputs.margin), inputs.mode === "vertical" ? "column" : "row", inputs.mode === "vertical" ? "height: 500px" : "width: 100%");
        };
        DxcWizardComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-wizard',
                        template: "<dxc-step \r\n    *ngFor=\"let step of steps; let i = index\"\r\n    [label]=\"step.label\"\r\n    [description]=\"step.description\"\r\n    [iconSrc]=\"step.iconSrc\"\r\n    [disabled]=\"step.disabled\"\r\n    [valid]=\"step.valid\"\r\n    [position]=\"i\"\r\n    [isCurrent]=\"i === innerCurrentStep\"\r\n    [isFirst]=\"i === 0\"\r\n    [isLast]=\"i === this.steps.length-1\"\r\n    [mode]=\"mode ? mode : 'horizontal'\"\r\n    [theme]=\"theme ? theme : 'light'\"\r\n    [currentStep]=\"innerCurrentStep\"\r\n    (click)=\"!step.disabled ? handleStepClick(i) : ''\">\r\n</dxc-step>",
                        providers: [CssUtils],
                        styles: [""]
                    }] }
        ];
        /** @nocollapse */
        DxcWizardComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcWizardComponent.propDecorators = {
            mode: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            currentStep: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            steps: [{ type: core.Input }],
            onStepClick: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }]
        };
        return DxcWizardComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcWizardComponent.prototype.mode;
        /** @type {?} */
        DxcWizardComponent.prototype.theme;
        /** @type {?} */
        DxcWizardComponent.prototype.currentStep;
        /** @type {?} */
        DxcWizardComponent.prototype.margin;
        /** @type {?} */
        DxcWizardComponent.prototype.steps;
        /** @type {?} */
        DxcWizardComponent.prototype.onStepClick;
        /** @type {?} */
        DxcWizardComponent.prototype.innerCurrentStep;
        /** @type {?} */
        DxcWizardComponent.prototype.className;
        /** @type {?} */
        DxcWizardComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcWizardComponent.prototype.utils;
    }
    var templateObject_1$o;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-wizard/dxc-step/dxc-step.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcStepComponent = /** @class */ (function () {
        function DxcStepComponent(utils) {
            this.utils = utils;
            this.validIcon = "../../../assets/valid_icon.svg";
            this.invalidIcon = "../../../assets/invalid_icon.svg";
            this.defaultInputs = new rxjs.BehaviorSubject({
                label: null,
                description: null,
                iconSrc: null,
                disabled: false,
                valid: null,
                mode: "horizontal",
                theme: "light",
                currentStep: 0
            });
        }
        /**
         * @return {?}
         */
        DxcStepComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcStepComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @return {?}
         */
        DxcStepComponent.prototype.ngDoCheck = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcStepComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$p || (templateObject_1$p = __makeTemplateObject(["\n      display: inline-flex;\n      ", "\n      flex-grow: ", ";\n      flex-direction: ", ";\n      ", "\n\n      .step {\n        border: none;\n        background: inherit;\n        display: flex;\n        justify-content: flex-start;\n        align-items: center;\n        margin: ", ";\n\n        padding: 0px;\n        ", "\n\n        &:focus {\n          outline: none;\n        }\n\n        &:hover {\n          ", "\n        }\n      }\n\n      .stepHeader {\n        position: relative;\n        display: inline-flex;\n        padding-bottom: 3px;\n      }\n\n      .iconContainer {\n        width: ", ";\n        height: ", ";\n\n        ", "\n\n        ", "\n\n        ", "\n\n        border-radius: 45px;\n        display: flex;\n        justify-content: center;\n        align-items: center;\n      }\n\n      .icon {\n        width: 19px;\n        height: 19px;\n      }\n\n      .number {\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: ", ";\n        opacity: 1;\n        margin: 0;\n      }\n\n      .validityIcon {\n        width: 18px;\n        height: 18px;\n        position: absolute;\n        bottom: 0px;\n        right: 0px;\n      }\n\n      .infoContainer {\n        margin-left: 10px;\n        color: ", ";\n      }\n\n      .label {\n        text-align: left;\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .description {\n        text-align: left;\n        font: Normal 12px/17px Open Sans;\n        letter-spacing: 0.58px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .stepSeparator {\n        width: ", ";\n        height: ", ";\n        ", "\n        border: 1px solid #D9D9D9;\n        opacity: 1;\n        flex-grow: 1;\n      }\n    "], ["\n      display: inline-flex;\n      ", "\n      flex-grow: ", ";\n      flex-direction: ", ";\n      ", "\n\n      .step {\n        border: none;\n        background: inherit;\n        display: flex;\n        justify-content: flex-start;\n        align-items: center;\n        margin: ",
                ";\n\n        padding: 0px;\n        ", "\n\n        &:focus {\n          outline: none;\n        }\n\n        &:hover {\n          ", "\n        }\n      }\n\n      .stepHeader {\n        position: relative;\n        display: inline-flex;\n        padding-bottom: 3px;\n      }\n\n      .iconContainer {\n        width: ", ";\n        height: ", ";\n\n        ",
                "\n\n        ",
                "\n\n        ",
                "\n\n        border-radius: 45px;\n        display: flex;\n        justify-content: center;\n        align-items: center;\n      }\n\n      .icon {\n        width: 19px;\n        height: 19px;\n      }\n\n      .number {\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: ",
                ";\n        opacity: 1;\n        margin: 0;\n      }\n\n      .validityIcon {\n        width: 18px;\n        height: 18px;\n        position: absolute;\n        bottom: 0px;\n        right: 0px;\n      }\n\n      .infoContainer {\n        margin-left: 10px;\n        color: ",
                ";\n      }\n\n      .label {\n        text-align: left;\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .description {\n        text-align: left;\n        font: Normal 12px/17px Open Sans;\n        letter-spacing: 0.58px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .stepSeparator {\n        width: ", ";\n        height: ", ";\n        ", "\n        border: 1px solid #D9D9D9;\n        opacity: 1;\n        flex-grow: 1;\n      }\n    "])), inputs.mode === "vertical" ? "" : "align-items: center;", inputs.isLast ? "0" : "1", inputs.mode === "vertical" ? "column" : "row", inputs.mode === "vertical" ? "width: 100%;" : "", inputs.isFirst ?
                inputs.mode === "vertical" ? "0 0 25px 0" : "0 25px 0 0"
                : inputs.isLast ?
                    inputs.mode === "vertical" ? "25px 0 0 0" : "0 0 0 25px"
                    : inputs.mode === "vertical" ? "25px 0" : "0 25px", inputs.disabled ? "cursor: not-allowed;" : "", inputs.disabled ? "" : "cursor: pointer;", !inputs.isCurrent && !inputs.disabled ? "32px" : "36px", !inputs.isCurrent && !inputs.disabled ? "32px" : "36px", !inputs.isCurrent && !inputs.disabled ?
                "border: 2px solid " + (inputs.theme === "light" ? "#000000" : "#FFFFFF") + ";" :
                "", inputs.disabled ?
                "background: #D9D9D9 0% 0% no-repeat padding-box;" : "", inputs.isCurrent ?
                "background: #FFED00 0% 0% no-repeat padding-box;" : "", !inputs.isCurrent && !inputs.disabled ?
                inputs.theme === "light" ? "#000000" : "#FFFFFF"
                : inputs.isCurrent ? "#000000" : "#666666", inputs.theme === "light" ?
                inputs.position <= inputs.currentStep ? "#000000" : "#666666" :
                inputs.position <= inputs.currentStep ? "#FFFFFF" : "#D9D9D9", inputs.mode === "horizontal" ? "" : "0", inputs.mode === "horizontal" ? "0" : "", inputs.mode === "vertical" ? "margin: 0 18px;" : "");
        };
        DxcStepComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-step',
                        template: "<button class=\"step\" [disabled]=\"disabled\">\r\n    <div class=\"stepHeader\">\r\n        <div class=\"iconContainer\">\r\n            <img class=\"icon\" *ngIf=\"iconSrc; else numberBlock\" [src]=\"iconSrc\" />\r\n            <ng-template #numberBlock>\r\n                <p class=\"number\">{{position+1}}</p>\r\n            </ng-template>\r\n        </div>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && valid\"\r\n            [src]=\"validIcon\"/>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && !valid\"\r\n            [src]=\"invalidIcon\"/>  \r\n    </div>\r\n    <div class=\"infoContainer\" *ngIf=\"label || description\">\r\n        <p class=\"label\" *ngIf=\"label\"> {{label}}</p>\r\n        <p class=\"description\" *ngIf=\"description\">{{description}}</p>\r\n    </div>\r\n</button>\r\n<div class=\"stepSeparator\" *ngIf=\"!isLast\"></div>"
                    }] }
        ];
        /** @nocollapse */
        DxcStepComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcStepComponent.propDecorators = {
            label: [{ type: core.Input }],
            description: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            valid: [{ type: core.Input }],
            position: [{ type: core.Input }],
            isCurrent: [{ type: core.Input }],
            isFirst: [{ type: core.Input }],
            isLast: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            currentStep: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }]
        };
        return DxcStepComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcStepComponent.prototype.label;
        /** @type {?} */
        DxcStepComponent.prototype.description;
        /** @type {?} */
        DxcStepComponent.prototype.iconSrc;
        /** @type {?} */
        DxcStepComponent.prototype.disabled;
        /** @type {?} */
        DxcStepComponent.prototype.valid;
        /** @type {?} */
        DxcStepComponent.prototype.position;
        /** @type {?} */
        DxcStepComponent.prototype.isCurrent;
        /** @type {?} */
        DxcStepComponent.prototype.isFirst;
        /** @type {?} */
        DxcStepComponent.prototype.isLast;
        /** @type {?} */
        DxcStepComponent.prototype.mode;
        /** @type {?} */
        DxcStepComponent.prototype.theme;
        /** @type {?} */
        DxcStepComponent.prototype.currentStep;
        /** @type {?} */
        DxcStepComponent.prototype.validIcon;
        /** @type {?} */
        DxcStepComponent.prototype.invalidIcon;
        /** @type {?} */
        DxcStepComponent.prototype.className;
        /** @type {?} */
        DxcStepComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcStepComponent.prototype.utils;
    }
    var templateObject_1$p;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-wizard/dxc-wizard.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcWizardModule = /** @class */ (function () {
        function DxcWizardModule() {
        }
        DxcWizardModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcWizardComponent, DxcStepComponent],
                        imports: [
                            common.CommonModule
                        ],
                        exports: [DxcWizardComponent, DxcStepComponent]
                    },] }
        ];
        return DxcWizardModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-link/dxc-link.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcLinkComponent = /** @class */ (function () {
        function DxcLinkComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                underlined: true,
                inheritColor: false,
                disabled: false,
                text: null,
                iconSrc: null,
                iconPosition: "before",
                href: null,
                newWindow: false,
                margin: null,
            });
        }
        /**
         * @return {?}
         */
        DxcLinkComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcLinkComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcLinkComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$q || (templateObject_1$q = __makeTemplateObject(["\n      a {\n        ", "\n\n        display: inline-flex;\n        align-items: center;\n        max-width: 100%;\n        font-size: 16px;\n        padding-bottom: 2px;\n        text-decoration: none;\n\n        ", "\n\n        ", "\n\n        color: ", " !important;\n\n        ", "\n\n        img {\n          width: 16px;\n          height: 16px;\n        }\n        .icon-before {\n          margin-right: 6px;\n        }\n        .icon-after {\n          margin-left: 6px;\n        }\n      }\n    "], ["\n      a {\n        ", "\n\n        display: inline-flex;\n        align-items: center;\n        max-width: 100%;\n        font-size: 16px;\n        padding-bottom: 2px;\n        text-decoration: none;\n\n        ",
                "\n\n        ", "\n\n        color: ",
                " !important;\n\n        ", "\n\n        img {\n          width: 16px;\n          height: 16px;\n        }\n        .icon-before {\n          margin-right: 6px;\n        }\n        .icon-after {\n          margin-left: 6px;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), inputs.underlined
                ? "padding-bottom: 1px !important;\n        border-bottom: 1px solid;"
                : "", inputs.disabled ? "pointer-events: none;" : "", inputs.disabled
                ? inputs.theme === "light"
                    ? "var(--disabledLightTheme, #525252)"
                    : "var(--disabledDarkTheme, #959595)"
                : !inputs.inheritColor
                    ? inputs.theme === "light"
                        ? "var(--lightThemeLink, #006BF6)"
                        : "var(--darkThemeLink, #4797FF)"
                    : inputs.theme === "dark"
                        ? "var(--white, #FFFFFF)"
                        : "inherit", this.getStateStyles(inputs));
        };
        /**
         * @private
         * @param {?} inputs
         * @return {?}
         */
        DxcLinkComponent.prototype.getStateStyles = /**
         * @private
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_2$j || (templateObject_2$j = __makeTemplateObject(["\n      &:hover {\n        color: ", " !important;\n        text-decoration: none;\n        padding-bottom: 1px !important;\n        border-bottom: 1px solid;\n        cursor: pointer;\n      }\n\n      &:visited {\n        ", "\n      }\n    "], ["\n      &:hover {\n        color: ",
                " !important;\n        text-decoration: none;\n        padding-bottom: 1px !important;\n        border-bottom: 1px solid;\n        cursor: pointer;\n      }\n\n      &:visited {\n        ",
                "\n      }\n    "])), inputs.theme === "light"
                ? "var(--lightThemeLink, #006BF6)"
                : "var(--darkThemeLink, #4797FF)", !inputs.disabled
                ? "color: " + (inputs.theme === "light"
                    ? "var(--lightVisitedLink, #8800F6)"
                    : "var(--darkVisitedLink, #C175FF)") + " !important;"
                : "");
        };
        DxcLinkComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-link",
                        template: "<a\r\n  [href]=\"href\"\r\n  [target]=\"newWindow? '_blank' : '_self'\"\r\n>\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  {{text}}\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'after'\"\r\n    class=\"icon-after\"\r\n  />\r\n</a>",
                        providers: [CssUtils]
                    }] }
        ];
        /** @nocollapse */
        DxcLinkComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcLinkComponent.propDecorators = {
            theme: [{ type: core.Input }],
            underlined: [{ type: core.Input }],
            inheritColor: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            text: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            iconPosition: [{ type: core.Input }],
            href: [{ type: core.Input }],
            newWindow: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }]
        };
        return DxcLinkComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcLinkComponent.prototype.theme;
        /** @type {?} */
        DxcLinkComponent.prototype.underlined;
        /** @type {?} */
        DxcLinkComponent.prototype.inheritColor;
        /** @type {?} */
        DxcLinkComponent.prototype.disabled;
        /** @type {?} */
        DxcLinkComponent.prototype.text;
        /** @type {?} */
        DxcLinkComponent.prototype.iconSrc;
        /** @type {?} */
        DxcLinkComponent.prototype.iconPosition;
        /** @type {?} */
        DxcLinkComponent.prototype.href;
        /** @type {?} */
        DxcLinkComponent.prototype.newWindow;
        /** @type {?} */
        DxcLinkComponent.prototype.margin;
        /** @type {?} */
        DxcLinkComponent.prototype.className;
        /** @type {?} */
        DxcLinkComponent.prototype.isLight;
        /** @type {?} */
        DxcLinkComponent.prototype.isDark;
        /** @type {?} */
        DxcLinkComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcLinkComponent.prototype.utils;
    }
    var templateObject_1$q, templateObject_2$j;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-link/dxc-link.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcLinkModule = /** @class */ (function () {
        function DxcLinkModule() {
        }
        DxcLinkModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcLinkComponent],
                        imports: [
                            common.CommonModule
                        ],
                        exports: [DxcLinkComponent]
                    },] }
        ];
        return DxcLinkModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-sidenav/dxc-sidenav.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSidenavComponent = /** @class */ (function () {
        function DxcSidenavComponent(utils, cdr) {
            this.utils = utils;
            this.cdr = cdr;
            this.mode = "overlay";
            this._displayArrow = true;
            this.defaultInputs = new rxjs.BehaviorSubject({
                arrowDistance: "",
                padding: null,
                displayArrow: true
            });
        }
        Object.defineProperty(DxcSidenavComponent.prototype, "displayArrow", {
            get: /**
             * @return {?}
             */
            function () {
                return this._displayArrow;
            },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._displayArrow = coercion.coerceBooleanProperty(value);
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @param {?} event
         * @return {?}
         */
        DxcSidenavComponent.prototype.onResize = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            if (this.isResponsive === false && this.displayArrow === false) {
                this.isShown = true;
            }
            this.updateCss();
        };
        /**
         * @return {?}
         */
        DxcSidenavComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(__assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }));
        };
        /**
         * @return {?}
         */
        DxcSidenavComponent.prototype.arrowClicked = /**
         * @return {?}
         */
        function () {
            this.isShown = !this.isShown;
            this.updateCss();
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcSidenavComponent.prototype.ngOnChanges = /**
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            if (this.sidenav) {
                this.updateCss();
            }
        };
        /**
         * @return {?}
         */
        DxcSidenavComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.updateCss();
            this.cdr.detectChanges();
        };
        /**
         * @return {?}
         */
        DxcSidenavComponent.prototype.updateCss = /**
         * @return {?}
         */
        function () {
            this.innerWidth = this.sidenav.nativeElement.clientWidth;
            if (this.innerWidth <= responsiveSizes.tablet) {
                this.isResponsive = true;
            }
            else {
                this.isResponsive = false;
                if (!this.displayArrow && !this.isShown) {
                    this.isShown = true;
                }
            }
            this.isShown =
                this.isShown !== undefined
                    ? this.isShown
                    : this.innerWidth <= responsiveSizes.tablet
                        ? false
                        : true;
            this.className = "" + this.getDynamicStyle(__assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }));
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcSidenavComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$r || (templateObject_1$r = __makeTemplateObject(["\n      .sidenavContainerClass {\n        display: flex;\n        position: relative;\n\n        .sidenavArrow {\n          width: 42px;\n          height: 42px;\n          background-color: #D9D9D980;\n          border-radius: 50%;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          position: absolute;\n          left: ", ";\n          top: ", ";\n          transform: ", ";\n          transition: transform 0.4s ease-in-out;\n          cursor: pointer;\n          z-index: ", ";\n          .sidenavArrowImage {\n            height: 18px;\n            width: 18px;\n            display: flex;\n            align-items: center;\n            margin-left: ", ";\n            transform: ", ";\n            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;\n          }\n        }\n\n        dxc-sidenav-menu {\n          display: flex;\n          flex-direction: column;\n          background-color: #f8f8f8;\n          width: ", ";\n          box-sizing: border-box;\n          ", "\n          z-index: ", ";\n          transform: ", ";\n          opacity: ", ";\n          visibility: ", ";\n          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;\n        }\n\n        dxc-sidenav-content {\n          box-sizing: border-box;\n          flex-grow: 1;\n          height: 100%;\n          ", "\n          margin-left: ", ";\n          transition: margin 0.4s ease-in-out;\n          width: ", ";\n        }\n      }\n    "], ["\n      .sidenavContainerClass {\n        display: flex;\n        position: relative;\n\n        .sidenavArrow {\n          width: 42px;\n          height: 42px;\n          background-color: #D9D9D980;\n          border-radius: 50%;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          position: absolute;\n          left: ",
                ";\n          top: ",
                ";\n          transform: ",
                ";\n          transition: transform 0.4s ease-in-out;\n          cursor: pointer;\n          z-index: ",
                ";\n          .sidenavArrowImage {\n            height: 18px;\n            width: 18px;\n            display: flex;\n            align-items: center;\n            margin-left: ", ";\n            transform: ", ";\n            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;\n          }\n        }\n\n        dxc-sidenav-menu {\n          display: flex;\n          flex-direction: column;\n          background-color: #f8f8f8;\n          width: ",
                ";\n          box-sizing: border-box;\n          ", "\n          z-index: ", ";\n          transform: ",
                ";\n          opacity: ", ";\n          visibility: ", ";\n          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;\n        }\n\n        dxc-sidenav-content {\n          box-sizing: border-box;\n          flex-grow: 1;\n          height: 100%;\n          ", "\n          margin-left: ",
                ";\n          transition: margin 0.4s ease-in-out;\n          width: ",
                ";\n        }\n      }\n    "])), inputs.innerWidth <= responsiveSizes.tablet
                ? "calc(60% - 21px)"
                : "279px", inputs.arrowDistance ? inputs.arrowDistance : "calc(50% - 21px)", inputs.isShown
                ? "translateX(0)"
                : !inputs.isShown
                    ? inputs.innerWidth <= responsiveSizes.tablet
                        ? "translateX(-" + (inputs.innerWidth * 0.6) + "px)"
                        : "translateX(-297px)"
                    : "", inputs.mode === "overlay" || this.isResponsive ? "401" : "auto", inputs.isShown ? "0px" : "10px", inputs.isShown ? "rotate(-180deg)" : "rotate(0deg)", inputs.innerWidth <= responsiveSizes.tablet ? "60%" : "300px", this.utils.getPaddings(inputs.padding), inputs.mode === "overlay" || inputs.isResponsive ? "400" : "auto", inputs.isShown
                ? "translateX(0)"
                : !inputs.isShown
                    ? "translateX(-100%)"
                    : "", inputs.isShown ? "1" : "0", inputs.isShown ? "visible" : "hidden", this.utils.getPaddings(inputs.padding), inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
                ? ""
                : !inputs.isResponsive
                    ? "-300px"
                    : "-60%", inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
                ? "calc(100% - 300px)"
                : "calc(100%)");
        };
        DxcSidenavComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-sidenav",
                        template: "<div [class]=\"className\">\r\n  <div #sidenavContainer class=\"sidenavContainerClass\">\r\n    <ng-content></ng-content>\r\n    <div *ngIf=\"displayArrow || isResponsive\" class=\"sidenavArrow\" (click)=\"arrowClicked()\">\r\n      <span class=\"sidenavArrowImage\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"15.995\"\r\n          height=\"10.01\"\r\n          viewBox=\"0 0 15.995 10.01\"\r\n        >\r\n          <path\r\n            id=\"arrow-to-right\"\r\n            d=\"M17.71,11.29l-4-4a1,1,0,0,0-1.42,1.42L14.59,11H3a1,1,0,0,0,0,2H14.59l-2.3,2.29a1,1,0,1,0,1.42,1.42l4-4a1.034,1.034,0,0,0,0-1.42Z\"\r\n            transform=\"translate(-2 -6.996)\"\r\n          />\r\n        </svg>\r\n      </span>\r\n    </div>\r\n  </div>\r\n</div>",
                        providers: [CssUtils],
                        styles: [":host{width:100%}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSidenavComponent.ctorParameters = function () { return [
            { type: CssUtils },
            { type: core.ChangeDetectorRef }
        ]; };
        DxcSidenavComponent.propDecorators = {
            arrowDistance: [{ type: core.Input }],
            mode: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            displayArrow: [{ type: core.Input }],
            sidenav: [{ type: core.ViewChild, args: ["sidenavContainer", { static: false },] }],
            onResize: [{ type: core.HostListener, args: ["window:resize", ["$event"],] }]
        };
        return DxcSidenavComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcSidenavComponent.prototype.className;
        /** @type {?} */
        DxcSidenavComponent.prototype.arrowDistance;
        /** @type {?} */
        DxcSidenavComponent.prototype.mode;
        /** @type {?} */
        DxcSidenavComponent.prototype.padding;
        /**
         * @type {?}
         * @private
         */
        DxcSidenavComponent.prototype._displayArrow;
        /** @type {?} */
        DxcSidenavComponent.prototype.innerWidth;
        /** @type {?} */
        DxcSidenavComponent.prototype.isResponsive;
        /** @type {?} */
        DxcSidenavComponent.prototype.isShown;
        /** @type {?} */
        DxcSidenavComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcSidenavComponent.prototype.sidenav;
        /** @type {?} */
        DxcSidenavComponent.prototype.sidenavArrow;
        /**
         * @type {?}
         * @private
         */
        DxcSidenavComponent.prototype.utils;
        /**
         * @type {?}
         * @private
         */
        DxcSidenavComponent.prototype.cdr;
    }
    var templateObject_1$r;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-sidenav/dxc-sidenav-menu/dxc-sidenav-menu.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSidenavMenuComponent = /** @class */ (function () {
        function DxcSidenavMenuComponent(cdRef) {
            this.cdRef = cdRef;
        }
        /**
         * @return {?}
         */
        DxcSidenavMenuComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @return {?}
         */
        DxcSidenavMenuComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
        };
        DxcSidenavMenuComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-sidenav-menu",
                        template: "<ng-content></ng-content>"
                    }] }
        ];
        /** @nocollapse */
        DxcSidenavMenuComponent.ctorParameters = function () { return [
            { type: core.ChangeDetectorRef }
        ]; };
        return DxcSidenavMenuComponent;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        DxcSidenavMenuComponent.prototype.cdRef;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-sidenav/dxc-sidenav-content/dxc-sidenav-content.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSidenavContentComponent = /** @class */ (function () {
        function DxcSidenavContentComponent(cdRef) {
            this.cdRef = cdRef;
        }
        /**
         * @return {?}
         */
        DxcSidenavContentComponent.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
        };
        /**
         * @return {?}
         */
        DxcSidenavContentComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
        };
        DxcSidenavContentComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-sidenav-content",
                        template: "<ng-content></ng-content>"
                    }] }
        ];
        /** @nocollapse */
        DxcSidenavContentComponent.ctorParameters = function () { return [
            { type: core.ChangeDetectorRef }
        ]; };
        return DxcSidenavContentComponent;
    }());
    if (false) {
        /**
         * @type {?}
         * @private
         */
        DxcSidenavContentComponent.prototype.cdRef;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-sidenav/dxc-sidenav.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcSideNavModule = /** @class */ (function () {
        function DxcSideNavModule() {
        }
        DxcSideNavModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [
                            DxcSidenavComponent,
                            DxcSidenavMenuComponent,
                            DxcSidenavContentComponent
                        ],
                        imports: [common.CommonModule],
                        exports: [
                            DxcSidenavComponent,
                            DxcSidenavMenuComponent,
                            DxcSidenavContentComponent
                        ]
                    },] }
        ];
        return DxcSideNavModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-heading/dxc-heading.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcHeadingComponent = /** @class */ (function () {
        function DxcHeadingComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                level: 1,
                text: null,
                weight: null,
                margin: null,
            });
        }
        /**
         * @return {?}
         */
        DxcHeadingComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            if (this.level == null) {
                this.level = 1;
            }
        };
        /**
         * @param {?} changes
         * @return {?}
         */
        DxcHeadingComponent.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            if (this.theme === "dark") {
                this.isLight = false;
                this.isDark = true;
            }
            else {
                this.isLight = true;
                this.isDark = false;
            }
            if (this.level == null) {
                this.level = 1;
            }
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
            this.defaultInputs.next(__assign({}, this.defaultInputs.getValue(), inputs));
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} inputs
         * @return {?}
         */
        DxcHeadingComponent.prototype.getDynamicStyle = /**
         * @param {?} inputs
         * @return {?}
         */
        function (inputs) {
            return emotion.css(templateObject_1$s || (templateObject_1$s = __makeTemplateObject(["\n      .container {\n        ", "\n      }\n\n      font-family: \"Open Sans\", sans-serif;\n      color: ", ";\n\n      h1 {\n        font-size: 60px;\n        line-height: 82px;\n        font-weight: ", ";\n        letter-spacing: -0.53px;\n      }\n\n      h2,\n      h3,\n      h4,\n      h5 {\n        font-weight: ", ";\n      }\n\n      h2 {\n        font-size: 48px;\n        line-height: 65px;\n        letter-spacing: 0px;\n      }\n\n      h3 {\n        font-size: 34px;\n        line-height: 46px;\n        letter-spacing: 0.24px;\n      }\n\n      h4 {\n        font-size: 24px;\n        line-height: 33px;\n        letter-spacing: 0px;\n      }\n\n      h5 {\n        font-size: 20px;\n        line-height: 27px;\n        letter-spacing: 0.26px;\n      }\n    "], ["\n      .container {\n        ", "\n      }\n\n      font-family: \"Open Sans\", sans-serif;\n      color: ",
                ";\n\n      h1 {\n        font-size: 60px;\n        line-height: 82px;\n        font-weight: ",
                ";\n        letter-spacing: -0.53px;\n      }\n\n      h2,\n      h3,\n      h4,\n      h5 {\n        font-weight: ",
                ";\n      }\n\n      h2 {\n        font-size: 48px;\n        line-height: 65px;\n        letter-spacing: 0px;\n      }\n\n      h3 {\n        font-size: 34px;\n        line-height: 46px;\n        letter-spacing: 0.24px;\n      }\n\n      h4 {\n        font-size: 24px;\n        line-height: 33px;\n        letter-spacing: 0px;\n      }\n\n      h5 {\n        font-size: 20px;\n        line-height: 27px;\n        letter-spacing: 0.26px;\n      }\n    "])), this.utils.getMargins(inputs.margin), inputs.theme === "light"
                ? "var(--lightThemeHeading, #000000DE)"
                : "var(--darkThemeHeading, #FFFFFF)", inputs.weight === "light" || inputs.weight == null
                ? 200
                : inputs.weight === "normal"
                    ? 400
                    : 600, inputs.weight === "normal" || inputs.weight == null
                ? 400
                : inputs.weight === "light"
                    ? 200
                    : 600);
        };
        DxcHeadingComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-heading",
                        template: "<div class=\"container\">\r\n  <h1 *ngIf=\"level === 1\">{{ text }}</h1>\r\n  <h2 *ngIf=\"level === 2\">{{ text }}</h2>\r\n  <h3 *ngIf=\"level === 3\">{{ text }}</h3>\r\n  <h4 *ngIf=\"level === 4\">{{ text }}</h4>\r\n  <h5 *ngIf=\"level === 5\">{{ text }}</h5>\r\n</div>\r\n",
                        providers: [CssUtils]
                    }] }
        ];
        /** @nocollapse */
        DxcHeadingComponent.ctorParameters = function () { return [
            { type: CssUtils }
        ]; };
        DxcHeadingComponent.propDecorators = {
            theme: [{ type: core.Input }],
            level: [{ type: core.Input }],
            text: [{ type: core.Input }],
            weight: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dark",] }]
        };
        return DxcHeadingComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcHeadingComponent.prototype.theme;
        /** @type {?} */
        DxcHeadingComponent.prototype.level;
        /** @type {?} */
        DxcHeadingComponent.prototype.text;
        /** @type {?} */
        DxcHeadingComponent.prototype.weight;
        /** @type {?} */
        DxcHeadingComponent.prototype.margin;
        /** @type {?} */
        DxcHeadingComponent.prototype.className;
        /** @type {?} */
        DxcHeadingComponent.prototype.isLight;
        /** @type {?} */
        DxcHeadingComponent.prototype.isDark;
        /** @type {?} */
        DxcHeadingComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcHeadingComponent.prototype.utils;
    }
    var templateObject_1$s;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-heading/dxc-heading.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcHeadingModule = /** @class */ (function () {
        function DxcHeadingModule() {
        }
        DxcHeadingModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcHeadingComponent],
                        imports: [
                            common.CommonModule
                        ],
                        exports: [DxcHeadingComponent]
                    },] }
        ];
        return DxcHeadingModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/tokens.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * Used to provide a table to some of the sub-components without causing a circular dependency.
     * \@docs-private
     * @type {?}
     */
    var DXC_RESULTSET_TABLE = new core.InjectionToken('DXC_RESULTSET_TABLE');

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/row.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * The row template that can be used by the mat-table. Should not be used outside of the
     * material library.
     * @type {?}
     */
    var CDK_ROW_TEMPLATE = "<ng-container cdkCellOutlet></ng-container>";
    /**
     * Base class for the CdkHeaderRowDef and CdkRowDef that handles checking their columns inputs
     * for changes and notifying the table.
     * @abstract
     */
    var   /**
     * Base class for the CdkHeaderRowDef and CdkRowDef that handles checking their columns inputs
     * for changes and notifying the table.
     * @abstract
     */
    BaseRowDef = /** @class */ (function () {
        function BaseRowDef(template, _differs) {
            this.template = template;
            this._differs = _differs;
        }
        /**
         * @param {?} changes
         * @return {?}
         */
        BaseRowDef.prototype.ngOnChanges = /**
         * @param {?} changes
         * @return {?}
         */
        function (changes) {
            // Create a new columns differ if one does not yet exist. Initialize it based on initial value
            // of the columns property or an empty array if none is provided.
            if (!this._columnsDiffer) {
                /** @type {?} */
                var columns = (changes['columns'] && changes['columns'].currentValue) || [];
                this._columnsDiffer = this._differs.find(columns).create();
                this._columnsDiffer.diff(columns);
            }
        };
        return BaseRowDef;
    }());
    if (false) {
        /**
         * The columns to be displayed on this row.
         * @type {?}
         */
        BaseRowDef.prototype.columns;
        /**
         * Differ used to check if any changes were made to the columns.
         * @type {?}
         * @protected
         */
        BaseRowDef.prototype._columnsDiffer;
        /**
         * \@docs-private
         * @type {?}
         */
        BaseRowDef.prototype.template;
        /**
         * @type {?}
         * @protected
         */
        BaseRowDef.prototype._differs;
    }
    /**
     * Data row definition for the CDK table.
     * Captures the header row's template and other row properties such as the columns to display and
     * a when predicate that describes when this row should be used.
     * @template T
     */
    var DxcRowDef = /** @class */ (function (_super) {
        __extends(DxcRowDef, _super);
        // TODO(andrewseguin): Add an input for providing a switch function to determine
        //   if this template should be used.
        function DxcRowDef(template, _differs, _table) {
            var _this = _super.call(this, template, _differs) || this;
            _this._table = _table;
            return _this;
        }
        DxcRowDef.decorators = [
            { type: core.Directive, args: [{
                        selector: '[dxcRowDef]',
                        inputs: ['columns: dxcRowDefColumns', 'when: dxcRowDefWhen'],
                    },] }
        ];
        /** @nocollapse */
        DxcRowDef.ctorParameters = function () { return [
            { type: core.TemplateRef },
            { type: core.IterableDiffers },
            { type: undefined, decorators: [{ type: core.Inject, args: [DXC_RESULTSET_TABLE,] }, { type: core.Optional }] }
        ]; };
        return DxcRowDef;
    }(BaseRowDef));
    if (false) {
        /**
         * Function that should return true if this row template should be used for the provided index
         * and row data. If left undefined, this row will be considered the default row template to use
         * when no other when functions return true for the data.
         * For every row, there must be at least one when function that passes or an undefined to default.
         * @type {?}
         */
        DxcRowDef.prototype.when;
        /** @type {?} */
        DxcRowDef.prototype._table;
    }
    /**
     * Context provided to the row cells when `multiTemplateDataRows` is false
     * @record
     * @template T
     */
    function DxcCellOutletRowContext() { }
    if (false) {
        /**
         * Data for the row that this cell is located within.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.$implicit;
        /**
         * Index of the data object in the provided data array.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.index;
        /**
         * Length of the number of total rows.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.count;
        /**
         * True if this cell is contained in the first row.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.first;
        /**
         * True if this cell is contained in the last row.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.last;
        /**
         * True if this cell is contained in a row with an even-numbered index.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.even;
        /**
         * True if this cell is contained in a row with an odd-numbered index.
         * @type {?|undefined}
         */
        DxcCellOutletRowContext.prototype.odd;
    }
    /**
     * Outlet for rendering cells inside of a row or header row.
     * \@docs-private
     */
    var DxcCellOutlet = /** @class */ (function () {
        function DxcCellOutlet(_viewContainer) {
            this._viewContainer = _viewContainer;
            DxcCellOutlet.mostRecentCellOutlet = this;
        }
        /**
         * @return {?}
         */
        DxcCellOutlet.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            // If this was the last outlet being rendered in the view, remove the reference
            // from the static property after it has been destroyed to avoid leaking memory.
            if (DxcCellOutlet.mostRecentCellOutlet === this) {
                DxcCellOutlet.mostRecentCellOutlet = null;
            }
        };
        /**
         * Static property containing the latest constructed instance of this class.
         * Used by the CDK table when each CdkHeaderRow and CdkRow component is created using
         * createEmbeddedView. After one of these components are created, this property will provide
         * a handle to provide that component's cells and context. After init, the CdkCellOutlet will
         * construct the cells with the provided context.
         */
        DxcCellOutlet.mostRecentCellOutlet = null;
        DxcCellOutlet.decorators = [
            { type: core.Directive, args: [{ selector: '[cdkCellOutlet]' },] }
        ];
        /** @nocollapse */
        DxcCellOutlet.ctorParameters = function () { return [
            { type: core.ViewContainerRef }
        ]; };
        return DxcCellOutlet;
    }());
    if (false) {
        /**
         * Static property containing the latest constructed instance of this class.
         * Used by the CDK table when each CdkHeaderRow and CdkRow component is created using
         * createEmbeddedView. After one of these components are created, this property will provide
         * a handle to provide that component's cells and context. After init, the CdkCellOutlet will
         * construct the cells with the provided context.
         * @type {?}
         */
        DxcCellOutlet.mostRecentCellOutlet;
        /**
         * The ordered list of cells to render within this outlet's view container
         * @type {?}
         */
        DxcCellOutlet.prototype.cells;
        /**
         * The data context to be provided to each cell
         * @type {?}
         */
        DxcCellOutlet.prototype.context;
        /** @type {?} */
        DxcCellOutlet.prototype._viewContainer;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/table-errors.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * @license
     * Copyright Google LLC All Rights Reserved.
     *
     * Use of this source code is governed by an MIT-style license that can be
     * found in the LICENSE file at https://angular.io/license
     */
    /**
     * Returns an error to be thrown when attempting to find an unexisting column.
     * \@docs-private
     * @param {?} id Id whose lookup failed.
     * @return {?}
     */
    function getTableUnknownColumnError(id) {
        return Error("Could not find column with id \"" + id + "\".");
    }
    /**
     * Returns an error to be thrown when two column definitions have the same name.
     * \@docs-private
     * @param {?} name
     * @return {?}
     */
    function getTableDuplicateColumnNameError(name) {
        return Error("Duplicate column definition name provided: \"" + name + "\".");
    }
    /**
     * Returns an error to be thrown when there are multiple rows that are missing a when function.
     * \@docs-private
     * @return {?}
     */
    function getTableMultipleDefaultRowDefsError() {
        return Error("There can only be one default row without a when predicate function.");
    }
    /**
     * Returns an error to be thrown when there are no matching row defs for a particular set of data.
     * \@docs-private
     * @param {?} data
     * @return {?}
     */
    function getTableMissingMatchingRowDefError(data) {
        return Error("Could not find a matching row definition for the" +
            ("provided row data: " + JSON.stringify(data)));
    }
    /**
     * Returns an error to be thrown when there is no row definitions present in the content.
     * \@docs-private
     * @return {?}
     */
    function getTableMissingRowDefsError() {
        return Error('Missing definitions for header, footer, and row; ' +
            'cannot determine which columns should be rendered.');
    }
    /**
     * Returns an error to be thrown when the data source does not match the compatible types.
     * \@docs-private
     * @return {?}
     */
    function getTableUnknownDataSourceError() {
        return Error("Provided data source did not match an array, Observable, or DataSource");
    }
    /**
     * Returns an error to be thrown when the text column cannot find a parent table to inject.
     * \@docs-private
     * @return {?}
     */
    function getTableTextColumnMissingParentTableError() {
        return Error("Text column could not find a parent table for registration.");
    }
    /**
     * Returns an error to be thrown when a table text column doesn't have a name.
     * \@docs-private
     * @return {?}
     */
    function getTableTextColumnMissingNameError() {
        return Error("Table text column must have a name.");
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/services/sort.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var SortService = /** @class */ (function () {
        function SortService() {
            //Map with all header's state
            this.mapStatesHeaders = new Map();
        }
        /** Get sorted list from given list, header's name and type of order ("asc" or "desc"). */
        /**
         * Get sorted list from given list, header's name and type of order ("asc" or "desc").
         * @param {?} collectionResource
         * @param {?} columnName
         * @param {?} order
         * @return {?}
         */
        SortService.prototype.getSortedList = /**
         * Get sorted list from given list, header's name and type of order ("asc" or "desc").
         * @param {?} collectionResource
         * @param {?} columnName
         * @param {?} order
         * @return {?}
         */
        function (collectionResource, columnName, order) {
            return collectionResource.sort(this.compareValues(columnName, order));
        };
        /** Compare values for sorting with given order ("asc" or "desc") and header's name. */
        /**
         * Compare values for sorting with given order ("asc" or "desc") and header's name.
         * @private
         * @param {?} key
         * @param {?} order
         * @return {?}
         */
        SortService.prototype.compareValues = /**
         * Compare values for sorting with given order ("asc" or "desc") and header's name.
         * @private
         * @param {?} key
         * @param {?} order
         * @return {?}
         */
        function (key, order) {
            return (/**
             * @param {?} a
             * @param {?} b
             * @return {?}
             */
            function innerSort(a, b) {
                if (!a.hasOwnProperty(key) || !b.hasOwnProperty(key)) {
                    return 0;
                }
                /** @type {?} */
                var varA = (typeof a[key] === 'string') ? a[key].toUpperCase() : a[key];
                /** @type {?} */
                var varB = (typeof b[key] === 'string') ? b[key].toUpperCase() : b[key];
                /** @type {?} */
                var comparison = 0;
                if (varA > varB) {
                    comparison = 1;
                }
                else if (varA < varB) {
                    comparison = -1;
                }
                return ((order === 'desc') ? (comparison * -1) : comparison);
            });
        };
        /** Set to default state the given header id (like "header-user"). */
        /**
         * Set to default state the given header id (like "header-user").
         * @param {?} id
         * @return {?}
         */
        SortService.prototype.removeOtherSortings = /**
         * Set to default state the given header id (like "header-user").
         * @param {?} id
         * @return {?}
         */
        function (id) {
            /** @type {?} */
            var columnName = id.split("-")[1];
            /** @type {?} */
            var className = id.split("-")[2];
            /** @type {?} */
            var spanIcon = document.getElementById("iconSort-" + columnName + "-" + className);
            spanIcon.innerHTML = this.getDefaultIcon(columnName);
            this.mapStatesHeaders.set(columnName, "default");
            document.getElementById(id).setAttribute("state", "default");
        };
        /** Set default icon to the header. */
        /**
         * Set default icon to the header.
         * @param {?} el
         * @return {?}
         */
        SortService.prototype.setDefaultIconSort = /**
         * Set default icon to the header.
         * @param {?} el
         * @return {?}
         */
        function (el) {
            /** @type {?} */
            var columnName = el.elementRef.nativeElement.id;
            el.elementRef.nativeElement.children[0].innerHTML = this.getDefaultIcon(columnName);
        };
        /** Set asc icon to the header. */
        /**
         * Set asc icon to the header.
         * @param {?} el
         * @return {?}
         */
        SortService.prototype.setAscIconSort = /**
         * Set asc icon to the header.
         * @param {?} el
         * @return {?}
         */
        function (el) {
            /** @type {?} */
            var columnName = el.elementRef.nativeElement.id;
            el.elementRef.nativeElement.children[0].innerHTML = this.getAscIcon(columnName);
        };
        /** Set desc icon to the header. */
        /**
         * Set desc icon to the header.
         * @param {?} el
         * @return {?}
         */
        SortService.prototype.setDescIconSort = /**
         * Set desc icon to the header.
         * @param {?} el
         * @return {?}
         */
        function (el) {
            /** @type {?} */
            var columnName = el.elementRef.nativeElement.id;
            el.elementRef.nativeElement.children[0].innerHTML = this.getDescIcon(columnName);
        };
        /** Return default icon for the given header. */
        /**
         * Return default icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        SortService.prototype.getDefaultIcon = /**
         * Return default icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        function (columnName) {
            return "<svg id=\"icon_default-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 5.83L15.17 9l1.41-1.41L12 3 7.41 7.59 8.83 9 12 5.83zm0 12.34L8.83 15l-1.41 1.41L12 21l4.59-4.59L15.17 15 12 18.17z\"/></svg>";
        };
        /** Return asc icon for the given header. */
        /**
         * Return asc icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        SortService.prototype.getAscIcon = /**
         * Return asc icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        function (columnName) {
            return "<svg id=\"icon_asc-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0V0z\" fill=\"none\"/><path d=\"M4 12l1.41 1.41L11 7.83V20h2V7.83l5.58 5.59L20 12l-8-8-8 8z\"/></svg>";
        };
        /** Return desc icon for the given header. */
        /**
         * Return desc icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        SortService.prototype.getDescIcon = /**
         * Return desc icon for the given header.
         * @param {?} columnName
         * @return {?}
         */
        function (columnName) {
            return "<svg id=\"icon_desc-" + columnName + "\" xmlns=\"http://www.w3.org/2000/svg\" height=\"14\" viewBox=\"0 0 24 24\" width=\"24\" fill=\"white\"><path d=\"M0 0h24v24H0V0z\" fill=\"none\"/><path d=\"M20 12l-1.41-1.41L13 16.17V4h-2v12.17l-5.58-5.59L4 12l8 8 8-8z\"/></svg>";
        };
        SortService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        SortService.ctorParameters = function () { return []; };
        /** @nocollapse */ SortService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function SortService_Factory() { return new SortService(); }, token: SortService, providedIn: "root" });
        return SortService;
    }());
    if (false) {
        /** @type {?} */
        SortService.prototype.defaultSort;
        /** @type {?} */
        SortService.prototype.ascSort;
        /** @type {?} */
        SortService.prototype.descSort;
        /** @type {?} */
        SortService.prototype.mapStatesHeaders;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/components/dxc-header-row/dxc-header-row.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcHeaderRowComponent = /** @class */ (function () {
        function DxcHeaderRowComponent(sortService) {
            this.sortService = sortService;
        }
        /**
         * @return {?}
         */
        DxcHeaderRowComponent.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.setSortIcon();
            this.setStyle();
        };
        /** Set style for sort header */
        /**
         * Set style for sort header
         * @private
         * @return {?}
         */
        DxcHeaderRowComponent.prototype.setStyle = /**
         * Set style for sort header
         * @private
         * @return {?}
         */
        function () {
            if (this.isSortable) {
                /** @type {?} */
                var divHeader = document.getElementById("header-" + this.columnName + "-" + this.parentClassName);
                divHeader.style.cursor = "pointer";
                divHeader.style.width = "fit-content";
            }
        };
        /** Paint icon for sorting depending on header state (up for asc, down for desc and default) */
        /**
         * Paint icon for sorting depending on header state (up for asc, down for desc and default)
         * @return {?}
         */
        DxcHeaderRowComponent.prototype.setSortIcon = /**
         * Paint icon for sorting depending on header state (up for asc, down for desc and default)
         * @return {?}
         */
        function () {
            if (this.isSortable) {
                /** @type {?} */
                var divHeader = document.getElementById("header-" + this.columnName + "-" + this.parentClassName);
                /** @type {?} */
                var spanIcon = document.getElementById("iconSort-" + this.columnName + "-" + this.parentClassName);
                switch (this.state) {
                    case "up":
                        /** @type {?} */
                        var up = this.sortService.getAscIcon(this.columnName);
                        spanIcon.insertAdjacentHTML('beforeend', up);
                        divHeader.setAttribute("state", this.state);
                        break;
                    case "down":
                        /** @type {?} */
                        var down = this.sortService.getDescIcon(this.columnName);
                        spanIcon.insertAdjacentHTML('beforeend', down);
                        divHeader.setAttribute("state", this.state);
                        break;
                    default:
                        /** @type {?} */
                        var defaultIcon = this.sortService.getDefaultIcon(this.columnName);
                        spanIcon.insertAdjacentHTML('beforeend', defaultIcon);
                        divHeader.setAttribute("state", this.state);
                        break;
                }
            }
        };
        DxcHeaderRowComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'th',
                        template: "<div ordering=\"{{isSortable}}\" id=\"header-{{columnName}}-{{parentClassName}}\">{{columnName}} <span id=\"iconSort-{{columnName}}-{{parentClassName}}\" *ngIf=\"isSortable\"></span></div>",
                        changeDetection: core.ChangeDetectionStrategy.Default,
                        encapsulation: core.ViewEncapsulation.None,
                        providers: [SortService]
                    }] }
        ];
        /** @nocollapse */
        DxcHeaderRowComponent.ctorParameters = function () { return [
            { type: SortService }
        ]; };
        return DxcHeaderRowComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcHeaderRowComponent.prototype.columnName;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.isSortable;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.defaultSort;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.ascSort;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.descSort;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.state;
        /** @type {?} */
        DxcHeaderRowComponent.prototype.parentClassName;
        /**
         * @type {?}
         * @private
         */
        DxcHeaderRowComponent.prototype.sortService;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/components/dxc-row/dxc-row.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcRowComponent = /** @class */ (function () {
        function DxcRowComponent() {
        }
        /**
         * @return {?}
         */
        DxcRowComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
        };
        DxcRowComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'tr',
                        template: "<ng-container cdkCellOutlet></ng-container>",
                        changeDetection: core.ChangeDetectionStrategy.Default,
                        encapsulation: core.ViewEncapsulation.None
                    }] }
        ];
        /** @nocollapse */
        DxcRowComponent.ctorParameters = function () { return []; };
        return DxcRowComponent;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/directives/dxc-cell-def.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * @record
     */
    function CellDef() { }
    if (false) {
        /** @type {?} */
        CellDef.prototype.template;
    }
    /**
     * Cell definition for a CDK table.
     * Captures the template of a column's data row cell as well as cell-specific properties.
     */
    var DxcCellDef = /** @class */ (function () {
        function DxcCellDef(template) {
            this.template = template;
        }
        DxcCellDef.decorators = [
            { type: core.Directive, args: [{ selector: '[dxcCellDef]' },] }
        ];
        /** @nocollapse */
        DxcCellDef.ctorParameters = function () { return [
            { type: core.TemplateRef }
        ]; };
        return DxcCellDef;
    }());
    if (false) {
        /** @type {?} */
        DxcCellDef.prototype.template;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/directives/dxc-column-def.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** Base interface for a cell definition. Captures a column's cell template definition. */
    // Boilerplate for applying mixins to CdkColumnDef.
    /**
     * \@docs-private
     */
    var /** Base interface for a cell definition. Captures a column's cell template definition. */
    // Boilerplate for applying mixins to CdkColumnDef.
    /**
     * \@docs-private
     */
    DxcColumnDefBase = /** @class */ (function () {
        function DxcColumnDefBase() {
        }
        return DxcColumnDefBase;
    }());
    /** @type {?} */
    var _DxcColumnDefBase = DxcColumnDefBase;
    /**
     * Column definition for the CDK table.
     * Defines a set of cells available for a table column.
     */
    var DxcColumnDef = /** @class */ (function (_super) {
        __extends(DxcColumnDef, _super);
        function DxcColumnDef(_table) {
            var _this = _super.call(this) || this;
            _this._table = _table;
            return _this;
        }
        Object.defineProperty(DxcColumnDef.prototype, "name", {
            /** Unique name for this column. */
            get: /**
             * Unique name for this column.
             * @return {?}
             */
            function () {
                return this._name;
            },
            set: /**
             * @param {?} name
             * @return {?}
             */
            function (name) {
                // If the directive is set without a name (updated programatically), then this setter will
                // trigger with an empty string and should not overwrite the programatically set value.
                if (name) {
                    this._name = name;
                }
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcColumnDef.prototype, "isSortable", {
            get: /**
             * @return {?}
             */
            function () { return this._isSortable; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (value) {
                    this._isSortable = coercion.coerceBooleanProperty(value);
                }
                else
                    this._isSortable = false;
            },
            enumerable: true,
            configurable: true
        });
        DxcColumnDef.decorators = [
            { type: core.Directive, args: [{
                        selector: '[dxcColumnDef]'
                    },] }
        ];
        /** @nocollapse */
        DxcColumnDef.ctorParameters = function () { return [
            { type: undefined, decorators: [{ type: core.Inject, args: [DXC_RESULTSET_TABLE,] }, { type: core.Optional }] }
        ]; };
        DxcColumnDef.propDecorators = {
            name: [{ type: core.Input, args: ['dxcColumnDef',] }],
            isSortable: [{ type: core.Input, args: ['isSortable',] }],
            cell: [{ type: core.ContentChild, args: [DxcCellDef, { static: true },] }]
        };
        return DxcColumnDef;
    }(_DxcColumnDefBase));
    if (false) {
        /** @type {?} */
        DxcColumnDef.prototype._name;
        /** @type {?} */
        DxcColumnDef.prototype._isSortable;
        /**
         * \@docs-private
         * @type {?}
         */
        DxcColumnDef.prototype.cell;
        /** @type {?} */
        DxcColumnDef.prototype._table;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/services/pagination.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var PaginationService = /** @class */ (function () {
        function PaginationService() {
            this.start = 0;
            this.end = 5;
        }
        /**
         * @param {?} pageNumber
         * @param {?} itemsPerPage
         * @param {?} callback
         * @return {?}
         */
        PaginationService.prototype.calculatePagination = /**
         * @param {?} pageNumber
         * @param {?} itemsPerPage
         * @param {?} callback
         * @return {?}
         */
        function (pageNumber, itemsPerPage, callback) {
            if (pageNumber === 0) {
                callback({ start: 0, end: 5 });
            }
            this.start = pageNumber * itemsPerPage - itemsPerPage;
            this.end = pageNumber * itemsPerPage;
            callback({ start: this.start, end: this.end });
        };
        /**
         * @return {?}
         */
        PaginationService.prototype.getCurrentStart = /**
         * @return {?}
         */
        function () {
            return this.start;
        };
        /**
         * @return {?}
         */
        PaginationService.prototype.getCurrentEnd = /**
         * @return {?}
         */
        function () {
            return this.end;
        };
        PaginationService.decorators = [
            { type: core.Injectable, args: [{
                        providedIn: 'root'
                    },] }
        ];
        /** @nocollapse */
        PaginationService.ctorParameters = function () { return []; };
        /** @nocollapse */ PaginationService.ngInjectableDef = core.ɵɵdefineInjectable({ factory: function PaginationService_Factory() { return new PaginationService(); }, token: PaginationService, providedIn: "root" });
        return PaginationService;
    }());
    if (false) {
        /** @type {?} */
        PaginationService.prototype.start;
        /** @type {?} */
        PaginationService.prototype.end;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/table.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * Interface used to provide an outlet for rows to be inserted into.
     * @record
     */
    function RowOutlet() { }
    if (false) {
        /** @type {?} */
        RowOutlet.prototype.viewContainer;
    }
    /**
     * Provides a handle for the table to grab the view container's ng-container to insert data rows.
     * \@docs-private
     */
    var HeaderOutlet = /** @class */ (function () {
        function HeaderOutlet(viewContainer, elementRef) {
            this.viewContainer = viewContainer;
            this.elementRef = elementRef;
        }
        HeaderOutlet.decorators = [
            { type: core.Directive, args: [{ selector: '[headerOutlet]' },] }
        ];
        /** @nocollapse */
        HeaderOutlet.ctorParameters = function () { return [
            { type: core.ViewContainerRef },
            { type: core.ElementRef }
        ]; };
        return HeaderOutlet;
    }());
    if (false) {
        /** @type {?} */
        HeaderOutlet.prototype.viewContainer;
        /** @type {?} */
        HeaderOutlet.prototype.elementRef;
    }
    /**
     * Provides a handle for the table to grab the view container's ng-container to insert data rows.
     * \@docs-private
     */
    var DataRowOutlet = /** @class */ (function () {
        function DataRowOutlet(viewContainer, elementRef) {
            this.viewContainer = viewContainer;
            this.elementRef = elementRef;
        }
        DataRowOutlet.decorators = [
            { type: core.Directive, args: [{ selector: '[rowOutlet]' },] }
        ];
        /** @nocollapse */
        DataRowOutlet.ctorParameters = function () { return [
            { type: core.ViewContainerRef },
            { type: core.ElementRef }
        ]; };
        return DataRowOutlet;
    }());
    if (false) {
        /** @type {?} */
        DataRowOutlet.prototype.viewContainer;
        /** @type {?} */
        DataRowOutlet.prototype.elementRef;
    }
    /**
     * Interface used to conveniently type the possible context interfaces for the render row.
     * \@docs-private
     * @record
     * @template T
     */
    function RowContext() { }
    /**
     * Class used to conveniently type the embedded view ref for rows with a context.
     * \@docs-private
     * @abstract
     * @template T
     */
    var /**
     * Class used to conveniently type the embedded view ref for rows with a context.
     * \@docs-private
     * @abstract
     * @template T
     */
    RowViewRef = /** @class */ (function (_super) {
        __extends(RowViewRef, _super);
        function RowViewRef() {
            return _super !== null && _super.apply(this, arguments) || this;
        }
        return RowViewRef;
    }(core.EmbeddedViewRef));
    /**
     * Set of properties that represents the identity of a single rendered row.
     *
     * When the table needs to determine the list of rows to render, it will do so by iterating through
     * each data object and evaluating its list of row templates to display (when multiTemplateDataRows
     * is false, there is only one template per data object). For each pair of data object and row
     * template, a `RenderRow` is added to the list of rows to render. If the data object and row
     * template pair has already been rendered, the previously used `RenderRow` is added; else a new
     * `RenderRow` is * created. Once the list is complete and all data objects have been itereated
     * through, a diff is performed to determine the changes that need to be made to the rendered rows.
     *
     * \@docs-private
     * @record
     * @template T
     */
    function RenderRow() { }
    if (false) {
        /** @type {?} */
        RenderRow.prototype.data;
        /** @type {?} */
        RenderRow.prototype.dataIndex;
        /** @type {?} */
        RenderRow.prototype.rowDef;
    }
    /**
     * @record
     */
    function Columns() { }
    if (false) {
        /** @type {?} */
        Columns.prototype.columns;
        /** @type {?} */
        Columns.prototype.labels;
    }
    /**
     * The table template that can be used by the mat-table. Should not be used outside of the
     * material library.
     * \@docs-private
     * @type {?}
     */
    var CDK_TABLE_TEMPLATE = "\n    <dxc-table [margin]=\"margin\">\n      <ng-container headerOutlet></ng-container>\n      <ng-container rowOutlet></ng-container>\n    </dxc-table>\n\n    <dxc-paginator *ngIf=\"totalItems !== null\"\n      [totalItems]=\"totalItems\"\n      [itemsPerPage]=\"itemsPerPage\"\n      [currentPage]=\"page\"\n      (nextFunction)=\"navigate($event, 'next')\"\n      (prevFunction)=\"navigate($event, 'prev')\"\n      (firstFunction)=\"navigate($event, 'first')\"\n      (lastFunction)=\"navigate($event, 'last')\"\n    ></dxc-paginator>\n\n\n";
    /**
     * A data table that can render a header row, data rows, and a footer row.
     * Uses the dataSource input to determine the data to be rendered. The data can be provided either
     * as a data array, an Observable stream that emits the data array to render, or a DataSource with a
     * connect function that will return an Observable stream that emits the data array to render.
     * @template T
     */
    var DxcResultTable = /** @class */ (function () {
        function DxcResultTable(_differs, _changeDetectorRef, _elementRef, role, _dir, _document, resolver, paginationService, sortService) {
            this._differs = _differs;
            this._changeDetectorRef = _changeDetectorRef;
            this._elementRef = _elementRef;
            this._dir = _dir;
            this.resolver = resolver;
            this.paginationService = paginationService;
            this.sortService = sortService;
            this.itemsPerPage = 5;
            this.collectionData = new rxjs.BehaviorSubject([]);
            this.displayedColumns = [];
            this.totalItems = 0;
            this.page = 1;
            /**
             * List of ordering directives.
             */
            this._allOrderingRefs = [];
            /**
             * Subject that emits when the component has been destroyed.
             */
            this._onDestroy = new rxjs.Subject();
            /**
             * Map of all the user's defined columns (header, data, and footer cell template) identified by
             * name. Collection populated by the column definitions gathered by `ContentChildren` as well as
             * any custom column definitions added to `_customColumnDefs`.
             */
            this._columnDefsByName = new Map();
            /**
             * Column definitions that were defined outside of the direct content children of the table.
             * These will be defined when, e.g., creating a wrapper around the cdkTable that has
             * column definitions as *its* content child.
             */
            this._customColumnDefs = new Set();
            /**
             * Cache of the latest rendered `RenderRow` objects as a map for easy retrieval when constructing
             * a new list of `RenderRow` objects for rendering rows. Since the new list is constructed with
             * the cached `RenderRow` objects when possible, the row identity is preserved when the data
             * and row template matches, which allows the `IterableDiffer` to check rows by reference
             * and understand which rows are added/moved/removed.
             *
             * Implemented as a map of maps where the first key is the `data: T` object and the second is the
             * `CdkRowDef<T>` object. With the two keys, the cache points to a `RenderRow<T>` object that
             * contains an array of created pairs. The array is necessary to handle cases where the data
             * array contains multiple duplicate data objects and each instantiated `RenderRow` must be
             * stored.
             */
            this._cachedRenderRowsMap = new Map();
            // TODO(andrewseguin): Remove max value as the end index
            //   and instead calculate the view on init and scroll.
            /**
             * Stream containing the latest information on what rows are being displayed on screen.
             * Can be used by the data source to as a heuristic of what data should be provided.
             *
             * \@docs-private
             */
            this.viewChange = new rxjs.BehaviorSubject({ start: 0, end: Number.MAX_VALUE });
            if (!role) {
                this._elementRef.nativeElement.setAttribute('role', 'grid');
            }
            this._document = _document;
            this._isNativeHtmlTable = this._elementRef.nativeElement.nodeName === 'TABLE';
            this.setClassName();
        }
        Object.defineProperty(DxcResultTable.prototype, "collectionResource", {
            get: /**
             * @return {?}
             */
            function () { return this._collectionResource; },
            set: /**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                this._collectionResource = coercion.coerceArray(value);
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(DxcResultTable.prototype, "trackBy", {
            /**
             * Tracking function that will be used to check the differences in data changes. Used similarly
             * to `ngFor` `trackBy` function. Optimize row operations by identifying a row based on its data
             * relative to the function to know if a row should be added/removed/moved.
             * Accepts a function that takes two parameters, `index` and `item`.
             */
            get: /**
             * Tracking function that will be used to check the differences in data changes. Used similarly
             * to `ngFor` `trackBy` function. Optimize row operations by identifying a row based on its data
             * relative to the function to know if a row should be added/removed/moved.
             * Accepts a function that takes two parameters, `index` and `item`.
             * @return {?}
             */
            function () {
                return this._trackByFn;
            },
            set: /**
             * @param {?} fn
             * @return {?}
             */
            function (fn) {
                if (core.isDevMode() && fn != null && typeof fn !== 'function' && (/** @type {?} */ (console)) &&
                    (/** @type {?} */ (console.warn))) {
                    console.warn("trackBy must be a function, but received " + JSON.stringify(fn) + ".");
                }
                this._trackByFn = fn;
            },
            enumerable: true,
            configurable: true
        });
        /**
         * @return {?}
         */
        DxcResultTable.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this.collectionData.next(this.collectionResource.slice(0, this.itemsPerPage));
            this.dataSource = new TableDataSource(this.collectionData);
            this.totalItems = this.collectionResource.length;
            if (this._isNativeHtmlTable) {
                this._applyNativeTableSections();
            }
            // Set up the trackBy function so that it uses the `RenderRow` as its identity by default. If
            // the user has provided a custom trackBy, return the result of that function as evaluated
            // with the values of the `RenderRow`'s data and index.
            this._dataDiffer = this._differs.find([]).create((/**
             * @param {?} _i
             * @param {?} dataRow
             * @return {?}
             */
            function (_i, dataRow) {
                return _this.trackBy ? _this.trackBy(dataRow.dataIndex, dataRow.data) : dataRow;
            }));
        };
        /**
         * @return {?}
         */
        DxcResultTable.prototype.ngAfterContentChecked = /**
         * @return {?}
         */
        function () {
            // Cache the row and column definitions gathered by ContentChildren and programmatic injection.
            //this._cacheRowDefs();
            this._cacheColumnDefs();
            // Render updates if the list of columns have been changed for the header, row, or footer defs.
            // If there is a data source and row definitions, connect to the data source unless a
            // connection has already been made.
            if (this.dataSource && !this._renderChangeSubscription) {
                this._observeRenderChanges();
            }
        };
        /**
         * @return {?}
         */
        DxcResultTable.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this._headerOutlet.viewContainer.clear();
            this._rowOutlet.viewContainer.clear();
            this._cachedRenderRowsMap.clear();
            this._onDestroy.next();
            this._onDestroy.complete();
            if (collections.isDataSource(this.dataSource)) {
                this.dataSource.disconnect(this);
            }
        };
        /**
         * @return {?}
         */
        DxcResultTable.prototype.renderHeaders = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this._headerOutlet.viewContainer.clear();
            if (this._columnDefsByName !== null) {
                this._columnDefsByName.forEach((/**
                 * @param {?} value
                 * @param {?} key
                 * @return {?}
                 */
                function (value, key) {
                    /** @type {?} */
                    var factory = _this.resolver.resolveComponentFactory(DxcHeaderRowComponent);
                    /** @type {?} */
                    var viewRef = _this._headerOutlet.viewContainer.createComponent(factory);
                    viewRef.instance.columnName = key;
                    viewRef.instance.isSortable = value._isSortable; //Save if header is sortable in the created component
                    viewRef.instance.state = _this.getMapStateHeaders().get(key); //Get header's current state for sorting and save it in the created component
                    viewRef.instance.parentClassName = _this.className; // just in case there ar more tables in the page
                    if (!_this.displayedColumns.includes(key)) {
                        _this.displayedColumns.push(key);
                    }
                }));
            }
        };
        /**
         * Renders rows based on the table's latest set of data, which was either provided directly as an
         * input or retrieved through an Observable stream (directly or from a DataSource).
         * Checks for differences in the data since the last diff to perform only the necessary
         * changes (add/remove/move rows).
         *
         * If the table's data source is a DataSource or Observable, this will be invoked automatically
         * each time the provided Observable stream emits a new data array. Otherwise if your data is
         * an array, this function will need to be called to render any changes.
         */
        /**
         * Renders rows based on the table's latest set of data, which was either provided directly as an
         * input or retrieved through an Observable stream (directly or from a DataSource).
         * Checks for differences in the data since the last diff to perform only the necessary
         * changes (add/remove/move rows).
         *
         * If the table's data source is a DataSource or Observable, this will be invoked automatically
         * each time the provided Observable stream emits a new data array. Otherwise if your data is
         * an array, this function will need to be called to render any changes.
         * @return {?}
         */
        DxcResultTable.prototype.renderRows = /**
         * Renders rows based on the table's latest set of data, which was either provided directly as an
         * input or retrieved through an Observable stream (directly or from a DataSource).
         * Checks for differences in the data since the last diff to perform only the necessary
         * changes (add/remove/move rows).
         *
         * If the table's data source is a DataSource or Observable, this will be invoked automatically
         * each time the provided Observable stream emits a new data array. Otherwise if your data is
         * an array, this function will need to be called to render any changes.
         * @return {?}
         */
        function () {
            var _this = this;
            this._renderRows = this._getAllRenderRows();
            /** @type {?} */
            var changes = this._dataDiffer.diff(this._renderRows);
            if (!changes) {
                return;
            }
            /** @type {?} */
            var viewContainer = this._rowOutlet.viewContainer;
            changes.forEachOperation((/**
             * @param {?} record
             * @param {?} prevIndex
             * @param {?} currentIndex
             * @return {?}
             */
            function (record, prevIndex, currentIndex) {
                if (record.previousIndex == null) {
                    _this._insertRow(record.item, (/** @type {?} */ (currentIndex)));
                }
                else if (currentIndex == null) {
                    viewContainer.remove((/** @type {?} */ (prevIndex)));
                }
                else {
                    /** @type {?} */
                    var view = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (prevIndex)))));
                    viewContainer.move((/** @type {?} */ (view)), currentIndex);
                }
            }));
            // Update the meta context of a row's context data (index, count, first, last, ...)
            this._updateRowIndexContext();
            // Update rows that did not get added/removed/moved but may have had their identity changed,
            // e.g. if trackBy matched data on some property but the actual data reference changed.
            changes.forEachIdentityChange((/**
             * @param {?} record
             * @return {?}
             */
            function (record) {
                /** @type {?} */
                var rowView = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (record.currentIndex)))));
                rowView.context.$implicit = record.item.data;
            }));
        };
        /**
         * Get the list of RenderRow objects to render according to the current list of data and defined
         * row definitions. If the previous list already contained a particular pair, it should be reused
         * so that the differ equates their references.
         */
        /**
         * Get the list of RenderRow objects to render according to the current list of data and defined
         * row definitions. If the previous list already contained a particular pair, it should be reused
         * so that the differ equates their references.
         * @private
         * @return {?}
         */
        DxcResultTable.prototype._getAllRenderRows = /**
         * Get the list of RenderRow objects to render according to the current list of data and defined
         * row definitions. If the previous list already contained a particular pair, it should be reused
         * so that the differ equates their references.
         * @private
         * @return {?}
         */
        function () {
            /** @type {?} */
            var renderRows = [];
            // Store the cache and create a new one. Any re-used RenderRow objects will be moved into the
            // new cache while unused ones can be picked up by garbage collection.
            /** @type {?} */
            var prevCachedRenderRows = this._cachedRenderRowsMap;
            this._cachedRenderRowsMap = new Map();
            // For each data object, get the list of rows that should be rendered, represented by the
            // respective `RenderRow` object which is the pair of `data` and `CdkRowDef`.
            for (var i = 0; i < this._data.length; i++) {
                /** @type {?} */
                var data = this._data[i];
                /** @type {?} */
                var renderRowsForData = this._getRenderRowsForData(data, i, prevCachedRenderRows.get(data));
                if (!this._cachedRenderRowsMap.has(data)) {
                    this._cachedRenderRowsMap.set(data, new WeakMap());
                }
                for (var j = 0; j < renderRowsForData.length; j++) {
                    /** @type {?} */
                    var renderRow = renderRowsForData[j];
                    /** @type {?} */
                    var cache = (/** @type {?} */ (this._cachedRenderRowsMap.get(renderRow.data)));
                    if (cache.has(renderRow.data)) {
                        (/** @type {?} */ (cache.get(renderRow.data))).push(renderRow);
                    }
                    else {
                        cache.set(renderRow.data, [renderRow]);
                        renderRows.push(renderRow);
                    }
                }
            }
            return renderRows;
        };
        /**
         * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
         * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
         * `(T, DxcRowDef)` pair.
         */
        /**
         * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
         * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
         * `(T, DxcRowDef)` pair.
         * @private
         * @param {?} data
         * @param {?} dataIndex
         * @param {?=} cache
         * @return {?}
         */
        DxcResultTable.prototype._getRenderRowsForData = /**
         * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
         * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
         * `(T, DxcRowDef)` pair.
         * @private
         * @param {?} data
         * @param {?} dataIndex
         * @param {?=} cache
         * @return {?}
         */
        function (data, dataIndex, cache) {
            return this.displayedColumns.map((/**
             * @param {?} rowDef
             * @return {?}
             */
            function (rowDef) {
                /** @type {?} */
                var cachedRenderRows = (cache && cache.has(rowDef)) ? (/** @type {?} */ (cache.get(rowDef))) : [];
                if (cachedRenderRows.length) {
                    /** @type {?} */
                    var dataRow = (/** @type {?} */ (cachedRenderRows.shift()));
                    dataRow.dataIndex = dataIndex;
                    return dataRow;
                }
                else {
                    return { data: data, rowDef: rowDef, dataIndex: dataIndex };
                }
            }));
        };
        /** Update the map containing the content's column definitions. */
        /**
         * Update the map containing the content's column definitions.
         * @private
         * @return {?}
         */
        DxcResultTable.prototype._cacheColumnDefs = /**
         * Update the map containing the content's column definitions.
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            this._columnDefsByName.clear();
            /** @type {?} */
            var columnDefs = mergeArrayAndSet(this._getOwnDefs(this._contentColumnDefs), this._customColumnDefs);
            columnDefs.forEach((/**
             * @param {?} columnDef
             * @return {?}
             */
            function (columnDef) {
                // if (this._columnDefsByName.has(columnDef.name)) {
                //   throw getTableDuplicateColumnNameError(columnDef.name);
                // }
                _this._columnDefsByName.set(columnDef.name, columnDef);
            }));
        };
        /** Set up a subscription for the data provided by the data source. */
        /**
         * Set up a subscription for the data provided by the data source.
         * @private
         * @return {?}
         */
        DxcResultTable.prototype._observeRenderChanges = /**
         * Set up a subscription for the data provided by the data source.
         * @private
         * @return {?}
         */
        function () {
            var _this = this;
            // If no data source has been set, there is nothing to observe for changes.
            if (!this.dataSource) {
                return;
            }
            /** @type {?} */
            var dataStream;
            if (collections.isDataSource(this.dataSource)) {
                dataStream = this.dataSource.connect(this);
            }
            else if (rxjs.isObservable(this.dataSource)) {
                dataStream = this.dataSource;
            }
            else if (Array.isArray(this.dataSource)) {
                dataStream = rxjs.of(this.dataSource);
            }
            if (dataStream === undefined) {
                throw getTableUnknownDataSourceError();
            }
            this._renderChangeSubscription = dataStream.pipe(operators.takeUntil(this._onDestroy)).subscribe((/**
             * @param {?} data
             * @return {?}
             */
            function (data) {
                _this._data = data || [];
                _this.renderHeaders();
                _this.renderRows();
            }));
        };
        /**
         * Create the embedded view for the data row template and place it in the correct index location
         * within the data row view container.
         */
        /**
         * Create the embedded view for the data row template and place it in the correct index location
         * within the data row view container.
         * @private
         * @param {?} renderRow
         * @param {?} renderIndex
         * @return {?}
         */
        DxcResultTable.prototype._insertRow = /**
         * Create the embedded view for the data row template and place it in the correct index location
         * within the data row view container.
         * @private
         * @param {?} renderRow
         * @param {?} renderIndex
         * @return {?}
         */
        function (renderRow, renderIndex) {
            /** @type {?} */
            var context = { $implicit: renderRow.data };
            this._renderRow(this._rowOutlet, renderRow, renderIndex, context);
        };
        /**
         * Creates a new row template in the outlet and fills it with the set of cell templates.
         * Optionally takes a context to provide to the row and cells, as well as an optional index
         * of where to place the new row template in the outlet.
         */
        /**
         * Creates a new row template in the outlet and fills it with the set of cell templates.
         * Optionally takes a context to provide to the row and cells, as well as an optional index
         * of where to place the new row template in the outlet.
         * @private
         * @param {?} outlet
         * @param {?} renderRow
         * @param {?} index
         * @param {?=} context
         * @return {?}
         */
        DxcResultTable.prototype._renderRow = /**
         * Creates a new row template in the outlet and fills it with the set of cell templates.
         * Optionally takes a context to provide to the row and cells, as well as an optional index
         * of where to place the new row template in the outlet.
         * @private
         * @param {?} outlet
         * @param {?} renderRow
         * @param {?} index
         * @param {?=} context
         * @return {?}
         */
        function (outlet, renderRow, index, context) {
            var e_1, _a;
            if (context === void 0) { context = {}; }
            // TODO(andrewseguin): enforce that one outlet was instantiated from createEmbeddedView
            /** @type {?} */
            var factory = this.resolver.resolveComponentFactory(DxcRowComponent);
            outlet.viewContainer.createComponent(factory, index);
            try {
                //outlet.viewContainer.createEmbeddedView(this.cdkRow.template, context, index);
                for (var _b = __values(this._getCellTemplates(renderRow)), _c = _b.next(); !_c.done; _c = _b.next()) {
                    var cellTemplate = _c.value;
                    if (DxcCellOutlet.mostRecentCellOutlet) {
                        DxcCellOutlet.mostRecentCellOutlet._viewContainer.createEmbeddedView(cellTemplate, context);
                    }
                }
            }
            catch (e_1_1) { e_1 = { error: e_1_1 }; }
            finally {
                try {
                    if (_c && !_c.done && (_a = _b.return)) _a.call(_b);
                }
                finally { if (e_1) throw e_1.error; }
            }
            this._changeDetectorRef.markForCheck();
        };
        /**
         * Updates the index-related context for each row to reflect any changes in the index of the rows,
         * e.g. first/last/even/odd.
         */
        /**
         * Updates the index-related context for each row to reflect any changes in the index of the rows,
         * e.g. first/last/even/odd.
         * @private
         * @return {?}
         */
        DxcResultTable.prototype._updateRowIndexContext = /**
         * Updates the index-related context for each row to reflect any changes in the index of the rows,
         * e.g. first/last/even/odd.
         * @private
         * @return {?}
         */
        function () {
            /** @type {?} */
            var viewContainer = this._rowOutlet.viewContainer;
            for (var renderIndex = 0, count = viewContainer.length; renderIndex < count; renderIndex++) {
                /** @type {?} */
                var viewRef = (/** @type {?} */ (viewContainer.get(renderIndex)));
                /** @type {?} */
                var context = (/** @type {?} */ (viewRef.context));
                context.count = count;
                context.first = renderIndex === 0;
                context.last = renderIndex === count - 1;
                context.even = renderIndex % 2 === 0;
                context.odd = !context.even;
                context.index = this._renderRows[renderIndex].dataIndex;
            }
        };
        /** Gets the column definitions for the provided row def. */
        /**
         * Gets the column definitions for the provided row def.
         * @private
         * @param {?} rowDef
         * @return {?}
         */
        DxcResultTable.prototype._getCellTemplates = /**
         * Gets the column definitions for the provided row def.
         * @private
         * @param {?} rowDef
         * @return {?}
         */
        function (rowDef) {
            var _this = this;
            if (!rowDef || !this.displayedColumns) {
                return [];
            }
            return Array.from(this.displayedColumns, (/**
             * @param {?} columnId
             * @return {?}
             */
            function (columnId) {
                /** @type {?} */
                var column = _this._columnDefsByName.get(columnId);
                return column.cell.template;
            }));
        };
        /** Adds native table sections (e.g. tbody) and moves the row outlets into them. */
        /**
         * Adds native table sections (e.g. tbody) and moves the row outlets into them.
         * @private
         * @return {?}
         */
        DxcResultTable.prototype._applyNativeTableSections = /**
         * Adds native table sections (e.g. tbody) and moves the row outlets into them.
         * @private
         * @return {?}
         */
        function () {
            var e_2, _a;
            /** @type {?} */
            var documentFragment = this._document.createDocumentFragment();
            /** @type {?} */
            var sections = [
                // {tag: 'thead', outlet: this._headerRowOutlet},
                { tag: 'tbody', outlet: this._rowOutlet }
            ];
            try {
                for (var sections_1 = __values(sections), sections_1_1 = sections_1.next(); !sections_1_1.done; sections_1_1 = sections_1.next()) {
                    var section = sections_1_1.value;
                    /** @type {?} */
                    var element = this._document.createElement(section.tag);
                    element.setAttribute('role', 'rowgroup');
                    element.appendChild(section.outlet.elementRef.nativeElement);
                    documentFragment.appendChild(element);
                }
            }
            catch (e_2_1) { e_2 = { error: e_2_1 }; }
            finally {
                try {
                    if (sections_1_1 && !sections_1_1.done && (_a = sections_1.return)) _a.call(sections_1);
                }
                finally { if (e_2) throw e_2.error; }
            }
            // Use a DocumentFragment so we don't hit the DOM on each iteration.
            this._elementRef.nativeElement.appendChild(documentFragment);
        };
        /** Filters definitions that belong to this table from a QueryList. */
        /**
         * Filters definitions that belong to this table from a QueryList.
         * @private
         * @template I
         * @param {?} items
         * @return {?}
         */
        DxcResultTable.prototype._getOwnDefs = /**
         * Filters definitions that belong to this table from a QueryList.
         * @private
         * @template I
         * @param {?} items
         * @return {?}
         */
        function (items) {
            var _this = this;
            return items.filter((/**
             * @param {?} item
             * @return {?}
             */
            function (item) { return !item._table || item._table === _this; }));
        };
        /** Calculate pagination for the data displayed in the table after click event */
        /**
         * Calculate pagination for the data displayed in the table after click event
         * @param {?} page
         * @param {?} operation
         * @return {?}
         */
        DxcResultTable.prototype.navigate = /**
         * Calculate pagination for the data displayed in the table after click event
         * @param {?} page
         * @param {?} operation
         * @return {?}
         */
        function (page, operation) {
            var _this = this;
            this.page = page;
            this.paginationService.calculatePagination(this.page, this.itemsPerPage, (/**
             * @param {?} parameters
             * @return {?}
             */
            function (parameters) {
                _this.collectionData.next(_this.collectionResource.slice(parameters.start, parameters.end));
            }));
        };
        /** Set to default others header's states if they are different to default state ("up" or "down"). */
        /**
         * Set to default others header's states if they are different to default state ("up" or "down").
         * @param {?} actualIdHeader
         * @return {?}
         */
        DxcResultTable.prototype.removeOtherSorts = /**
         * Set to default others header's states if they are different to default state ("up" or "down").
         * @param {?} actualIdHeader
         * @return {?}
         */
        function (actualIdHeader) {
            var _this = this;
            this._allOrderingRefs.forEach((/**
             * @param {?} element
             * @return {?}
             */
            function (element) {
                /** @type {?} */
                var nativeElement = element.elementRef.nativeElement;
                if (actualIdHeader != nativeElement.id) {
                    /** @type {?} */
                    var stateElement = nativeElement.getAttribute("state");
                    if (stateElement === "up" || stateElement === "down") {
                        _this.sortService.removeOtherSortings(nativeElement.id);
                    }
                }
            }));
        };
        /**
         * @return {?}
         */
        DxcResultTable.prototype.ngAfterViewInit = /**
         * @return {?}
         */
        function () {
            this.setDefaultStateHeaders();
        };
        /** Set to default all headers that are sortable. */
        /**
         * Set to default all headers that are sortable.
         * @return {?}
         */
        DxcResultTable.prototype.setDefaultStateHeaders = /**
         * Set to default all headers that are sortable.
         * @return {?}
         */
        function () {
            var _this = this;
            this._allOrderingRefs.forEach((/**
             * @param {?} element
             * @return {?}
             */
            function (element) {
                /** @type {?} */
                var id = element.elementRef.nativeElement.id;
                /** @type {?} */
                var columnName = id.split("-")[1];
                _this.sortService.mapStatesHeaders.set(columnName, "default");
            }));
        };
        /** Register all ordering directives references. */
        /**
         * Register all ordering directives references.
         * @param {?} ref
         * @return {?}
         */
        DxcResultTable.prototype.registerOrderingRef = /**
         * Register all ordering directives references.
         * @param {?} ref
         * @return {?}
         */
        function (ref) {
            this._allOrderingRefs.push(ref);
        };
        /** Sort row elements from given column depending on given state. */
        /**
         * Sort row elements from given column depending on given state.
         * @param {?} columnName
         * @param {?} state
         * @return {?}
         */
        DxcResultTable.prototype.sortCells = /**
         * Sort row elements from given column depending on given state.
         * @param {?} columnName
         * @param {?} state
         * @return {?}
         */
        function (columnName, state) {
            /** @type {?} */
            var start = this.paginationService.getCurrentStart();
            /** @type {?} */
            var end = this.paginationService.getCurrentEnd();
            /** @type {?} */
            var list;
            if (state === "up") {
                list = this.ascSort(columnName, start, end);
            }
            else if (state === "down") {
                list = this.descSort(columnName, start, end);
            }
            this.collectionData.next(list);
        };
        /** Sort row elements by ascendant */
        /**
         * Sort row elements by ascendant
         * @param {?} columnName
         * @param {?} start
         * @param {?} end
         * @return {?}
         */
        DxcResultTable.prototype.ascSort = /**
         * Sort row elements by ascendant
         * @param {?} columnName
         * @param {?} start
         * @param {?} end
         * @return {?}
         */
        function (columnName, start, end) {
            return this.sortService.getSortedList(this.collectionResource, columnName, 'asc').slice(start, end);
        };
        /** Sort row elements by descendant */
        /**
         * Sort row elements by descendant
         * @param {?} columnName
         * @param {?} start
         * @param {?} end
         * @return {?}
         */
        DxcResultTable.prototype.descSort = /**
         * Sort row elements by descendant
         * @param {?} columnName
         * @param {?} start
         * @param {?} end
         * @return {?}
         */
        function (columnName, start, end) {
            return this.sortService.getSortedList(this.collectionResource, columnName, 'desc').slice(start, end);
        };
        /** Change icon to up icon */
        /**
         * Change icon to up icon
         * @param {?} el
         * @return {?}
         */
        DxcResultTable.prototype.changeAscIcon = /**
         * Change icon to up icon
         * @param {?} el
         * @return {?}
         */
        function (el) {
            this.sortService.setAscIconSort(el);
        };
        /** Change icon to down icon */
        /**
         * Change icon to down icon
         * @param {?} el
         * @return {?}
         */
        DxcResultTable.prototype.changeDescIcon = /**
         * Change icon to down icon
         * @param {?} el
         * @return {?}
         */
        function (el) {
            this.sortService.setDescIconSort(el);
        };
        /** Change icon to default icon */
        /**
         * Change icon to default icon
         * @param {?} el
         * @return {?}
         */
        DxcResultTable.prototype.changeDefaultIcon = /**
         * Change icon to default icon
         * @param {?} el
         * @return {?}
         */
        function (el) {
            this.sortService.setDefaultIconSort(el);
        };
        /** Return map with header's states */
        /**
         * Return map with header's states
         * @return {?}
         */
        DxcResultTable.prototype.getMapStateHeaders = /**
         * Return map with header's states
         * @return {?}
         */
        function () {
            return this.sortService.mapStatesHeaders;
        };
        //It is needed to give a unique id to the resultset table
        //It is needed to give a unique id to the resultset table
        /**
         * @return {?}
         */
        DxcResultTable.prototype.setClassName = 
        //It is needed to give a unique id to the resultset table
        /**
         * @return {?}
         */
        function () {
            this.className = Math.round(Math.random() * 100000000000);
            /** @type {?} */
            var element = document.getElementsByClassName(this.className)[0];
            while (element != undefined) {
                this.className = Math.round(Math.random() * 100000000000);
                element = document.getElementsByClassName(this.className)[0];
            }
        };
        DxcResultTable.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-resultset-table, table[dxc-resultset-table]',
                        exportAs: 'dxcResultsetTable',
                        template: CDK_TABLE_TEMPLATE,
                        encapsulation: core.ViewEncapsulation.None,
                        // The "OnPush" status for the `MatTable` component is effectively a noop, so we are removing it.
                        // The view for `MatTable` consists entirely of templates declared in other views. As they are
                        // declared elsewhere, they are checked when their declaration points are checked.
                        // tslint:disable-next-line:validate-decorators
                        changeDetection: core.ChangeDetectionStrategy.Default,
                        providers: [{ provide: DXC_RESULTSET_TABLE, useExisting: DxcResultTable },
                            PaginationService, SortService]
                    }] }
        ];
        /** @nocollapse */
        DxcResultTable.ctorParameters = function () { return [
            { type: core.IterableDiffers },
            { type: core.ChangeDetectorRef },
            { type: core.ElementRef },
            { type: String, decorators: [{ type: core.Attribute, args: ['role',] }] },
            { type: bidi.Directionality, decorators: [{ type: core.Optional }] },
            { type: undefined, decorators: [{ type: core.Inject, args: [common.DOCUMENT,] }] },
            { type: core.ComponentFactoryResolver },
            { type: PaginationService },
            { type: SortService }
        ]; };
        DxcResultTable.propDecorators = {
            itemsPerPage: [{ type: core.Input }],
            collectionResource: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            trackBy: [{ type: core.Input }],
            _headerOutlet: [{ type: core.ViewChild, args: [HeaderOutlet, { static: true },] }],
            _rowOutlet: [{ type: core.ViewChild, args: [DataRowOutlet, { static: true },] }],
            _contentColumnDefs: [{ type: core.ContentChildren, args: [DxcColumnDef, { descendants: true },] }]
        };
        return DxcResultTable;
    }());
    if (false) {
        /** @type {?} */
        DxcResultTable.prototype.itemsPerPage;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._collectionResource;
        /** @type {?} */
        DxcResultTable.prototype.margin;
        /** @type {?} */
        DxcResultTable.prototype.collectionData;
        /** @type {?} */
        DxcResultTable.prototype.displayedColumns;
        /** @type {?} */
        DxcResultTable.prototype.totalItems;
        /** @type {?} */
        DxcResultTable.prototype.fetchStatus;
        /** @type {?} */
        DxcResultTable.prototype.page;
        /** @type {?} */
        DxcResultTable.prototype.className;
        /**
         * List of ordering directives.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._allOrderingRefs;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._document;
        /**
         * Latest data provided by the data source.
         * @type {?}
         * @protected
         */
        DxcResultTable.prototype._data;
        /**
         * Subject that emits when the component has been destroyed.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._onDestroy;
        /**
         * List of the rendered rows as identified by their `RenderRow` object.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._renderRows;
        /**
         * Subscription that listens for the data provided by the data source.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._renderChangeSubscription;
        /**
         * Map of all the user's defined columns (header, data, and footer cell template) identified by
         * name. Collection populated by the column definitions gathered by `ContentChildren` as well as
         * any custom column definitions added to `_customColumnDefs`.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._columnDefsByName;
        /**
         * Differ used to find the changes in the data provided by the data source.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._dataDiffer;
        /**
         * Column definitions that were defined outside of the direct content children of the table.
         * These will be defined when, e.g., creating a wrapper around the cdkTable that has
         * column definitions as *its* content child.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._customColumnDefs;
        /**
         * Cache of the latest rendered `RenderRow` objects as a map for easy retrieval when constructing
         * a new list of `RenderRow` objects for rendering rows. Since the new list is constructed with
         * the cached `RenderRow` objects when possible, the row identity is preserved when the data
         * and row template matches, which allows the `IterableDiffer` to check rows by reference
         * and understand which rows are added/moved/removed.
         *
         * Implemented as a map of maps where the first key is the `data: T` object and the second is the
         * `CdkRowDef<T>` object. With the two keys, the cache points to a `RenderRow<T>` object that
         * contains an array of created pairs. The array is necessary to handle cases where the data
         * array contains multiple duplicate data objects and each instantiated `RenderRow` must be
         * stored.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._cachedRenderRowsMap;
        /**
         * Whether the table is applied to a native `<table>`.
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._isNativeHtmlTable;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype._trackByFn;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype.dataSource;
        /**
         * Stream containing the latest information on what rows are being displayed on screen.
         * Can be used by the data source to as a heuristic of what data should be provided.
         *
         * \@docs-private
         * @type {?}
         */
        DxcResultTable.prototype.viewChange;
        /** @type {?} */
        DxcResultTable.prototype._headerOutlet;
        /** @type {?} */
        DxcResultTable.prototype._rowOutlet;
        /**
         * The column definitions provided by the user that contain what the header, data, and footer
         * cells should render for each column.
         * @type {?}
         */
        DxcResultTable.prototype._contentColumnDefs;
        /**
         * @type {?}
         * @protected
         */
        DxcResultTable.prototype._differs;
        /**
         * @type {?}
         * @protected
         */
        DxcResultTable.prototype._changeDetectorRef;
        /**
         * @type {?}
         * @protected
         */
        DxcResultTable.prototype._elementRef;
        /**
         * @type {?}
         * @protected
         */
        DxcResultTable.prototype._dir;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype.resolver;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype.paginationService;
        /**
         * @type {?}
         * @private
         */
        DxcResultTable.prototype.sortService;
    }
    /**
     * Utility function that gets a merged list of the entries in an array and values of a Set.
     * @template T
     * @param {?} array
     * @param {?} set
     * @return {?}
     */
    function mergeArrayAndSet(array, set) {
        return array.concat(Array.from(set));
    }
    var TableDataSource = /** @class */ (function (_super) {
        __extends(TableDataSource, _super);
        function TableDataSource(items) {
            var _this = _super.call(this) || this;
            /**
             * Stream of data that is provided to the table.
             */
            _this.data = new rxjs.BehaviorSubject([]);
            _this.data = items;
            return _this;
        }
        /**
         * @return {?}
         */
        TableDataSource.prototype.getData = /**
         * @return {?}
         */
        function () {
            return this.data;
        };
        /** Connect function called by the table to retrieve one stream containing the data to render. */
        /**
         * Connect function called by the table to retrieve one stream containing the data to render.
         * @return {?}
         */
        TableDataSource.prototype.connect = /**
         * Connect function called by the table to retrieve one stream containing the data to render.
         * @return {?}
         */
        function () {
            return this.data;
        };
        /**
         * @return {?}
         */
        TableDataSource.prototype.disconnect = /**
         * @return {?}
         */
        function () { };
        return TableDataSource;
    }(collections.DataSource));
    if (false) {
        /**
         * Stream of data that is provided to the table.
         * @type {?}
         */
        TableDataSource.prototype.data;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/directives/sorting.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /**
     * Provides a handle for sorting rows using table's headers.
     * \@docs-private
     */
    var Ordering = /** @class */ (function () {
        function Ordering(elementRef, viewContainerRef, parent) {
            this.elementRef = elementRef;
            this.viewContainerRef = viewContainerRef;
            if (parent) {
                this.parent = parent;
                //Register directive in the parent
                parent.registerOrderingRef(this);
            }
        }
        //Click event to change states and icons
        //Click event to change states and icons
        /**
         * @return {?}
         */
        Ordering.prototype.click = 
        //Click event to change states and icons
        /**
         * @return {?}
         */
        function () {
            if (this.ordering === "true") {
                /** @type {?} */
                var idHeader = this.elementRef.nativeElement.id;
                //Example: header-user
                /** @type {?} */
                var columnName = idHeader.split("-")[1];
                this.state = this.parent.getMapStateHeaders().get(columnName);
                if (this.state === "default" || this.state === "down") {
                    this.state = "up";
                    this.parent.getMapStateHeaders().set(columnName, "up");
                    this.parent.changeAscIcon(this);
                }
                else if (this.state === "up") {
                    this.state = "down";
                    this.parent.getMapStateHeaders().set(columnName, "down");
                    this.parent.changeDescIcon(this);
                }
                /** @type {?} */
                var divHeader = document.getElementById(idHeader);
                divHeader.setAttribute("state", this.state);
                this.parent.removeOtherSorts(idHeader); //Remove all header's state different from default state.
                this.parent.sortCells(columnName, this.state); //Sort all data
                this.parent.navigate(1, 'first'); //Navegate to first page from paginator
            }
        };
        Ordering.decorators = [
            { type: core.Directive, args: [{ selector: '[ordering]' },] }
        ];
        /** @nocollapse */
        Ordering.ctorParameters = function () { return [
            { type: core.ElementRef },
            { type: core.ViewContainerRef },
            { type: DxcResultTable, decorators: [{ type: core.Optional }] }
        ]; };
        Ordering.propDecorators = {
            ordering: [{ type: core.Input, args: ['ordering',] }],
            click: [{ type: core.HostListener, args: ['click',] }]
        };
        return Ordering;
    }());
    if (false) {
        /** @type {?} */
        Ordering.prototype.state;
        /** @type {?} */
        Ordering.prototype.ordering;
        /** @type {?} */
        Ordering.prototype.parent;
        /** @type {?} */
        Ordering.prototype.elementRef;
        /** @type {?} */
        Ordering.prototype.viewContainerRef;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-resultable/table-module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var DECLARATIONS = [
        DxcResultTable,
        DxcRowDef,
        DxcCellDef,
        DxcCellOutlet,
        DxcColumnDef,
        DxcHeaderRowComponent,
        HeaderOutlet,
        DataRowOutlet,
        DxcRowComponent,
        Ordering
    ];
    /** @type {?} */
    var EXPORTED_DECLARATIONS = [
        DxcResultTable,
        DxcCellDef,
        DxcColumnDef,
        Ordering
    ];
    var DxcResultsetTableModule = /** @class */ (function () {
        function DxcResultsetTableModule() {
        }
        DxcResultsetTableModule.decorators = [
            { type: core.NgModule, args: [{
                        exports: [
                            EXPORTED_DECLARATIONS
                        ],
                        imports: [
                            forms.FormsModule,
                            common.CommonModule,
                            DxcTableModule,
                            DxcPaginatorModule
                        ],
                        declarations: DECLARATIONS,
                        entryComponents: [
                            DxcRowComponent,
                            DxcHeaderRowComponent
                        ]
                    },] }
        ];
        return DxcResultsetTableModule;
    }());

    exports.BaseRowDef = BaseRowDef;
    exports.CDK_ROW_TEMPLATE = CDK_ROW_TEMPLATE;
    exports.CDK_TABLE_TEMPLATE = CDK_TABLE_TEMPLATE;
    exports.DXCAlertModule = DXCAlertModule;
    exports.DXCDialogModule = DXCDialogModule;
    exports.DXCDropdownModule = DXCDropdownModule;
    exports.DXCFooterModule = DXCFooterModule;
    exports.DXCHeaderModule = DXCHeaderModule;
    exports.DXCInputTextModule = DXCInputTextModule;
    exports.DXCSelectModule = DXCSelectModule;
    exports.DXCToggleModule = DXCToggleModule;
    exports.DXCUploadModule = DXCUploadModule;
    exports.DataRowOutlet = DataRowOutlet;
    exports.DxcAccordionComponent = DxcAccordionComponent;
    exports.DxcAccordionModule = DxcAccordionModule;
    exports.DxcAlertComponent = DxcAlertComponent;
    exports.DxcBoxComponent = DxcBoxComponent;
    exports.DxcBoxModule = DxcBoxModule;
    exports.DxcButtonComponent = DxcButtonComponent;
    exports.DxcButtonModule = DxcButtonModule;
    exports.DxcCardComponent = DxcCardComponent;
    exports.DxcCardModule = DxcCardModule;
    exports.DxcCellDef = DxcCellDef;
    exports.DxcCellOutlet = DxcCellOutlet;
    exports.DxcCheckboxComponent = DxcCheckboxComponent;
    exports.DxcCheckboxModule = DxcCheckboxModule;
    exports.DxcColumnDef = DxcColumnDef;
    exports.DxcDateComponent = DxcDateComponent;
    exports.DxcDateModule = DxcDateModule;
    exports.DxcDialogComponent = DxcDialogComponent;
    exports.DxcDropdownComponent = DxcDropdownComponent;
    exports.DxcFooterComponent = DxcFooterComponent;
    exports.DxcHeaderComponent = DxcHeaderComponent;
    exports.DxcHeaderRowComponent = DxcHeaderRowComponent;
    exports.DxcHeadingComponent = DxcHeadingComponent;
    exports.DxcHeadingModule = DxcHeadingModule;
    exports.DxcLinkComponent = DxcLinkComponent;
    exports.DxcLinkModule = DxcLinkModule;
    exports.DxcPaginatorComponent = DxcPaginatorComponent;
    exports.DxcPaginatorModule = DxcPaginatorModule;
    exports.DxcProgressbarComponent = DxcProgressbarComponent;
    exports.DxcProgressbarModule = DxcProgressbarModule;
    exports.DxcRadioComponent = DxcRadioComponent;
    exports.DxcRadioModule = DxcRadioModule;
    exports.DxcResultTable = DxcResultTable;
    exports.DxcResultsetTableModule = DxcResultsetTableModule;
    exports.DxcRowComponent = DxcRowComponent;
    exports.DxcRowDef = DxcRowDef;
    exports.DxcSelectComponent = DxcSelectComponent;
    exports.DxcSideNavModule = DxcSideNavModule;
    exports.DxcSidenavComponent = DxcSidenavComponent;
    exports.DxcSidenavContentComponent = DxcSidenavContentComponent;
    exports.DxcSidenavMenuComponent = DxcSidenavMenuComponent;
    exports.DxcSliderComponent = DxcSliderComponent;
    exports.DxcSliderModule = DxcSliderModule;
    exports.DxcSpinnerComponent = DxcSpinnerComponent;
    exports.DxcSpinnerModule = DxcSpinnerModule;
    exports.DxcSwitchComponent = DxcSwitchComponent;
    exports.DxcSwitchModule = DxcSwitchModule;
    exports.DxcTabbedSectionComponent = DxcTabbedSectionComponent;
    exports.DxcTabbedSectionModule = DxcTabbedSectionModule;
    exports.DxcTableComponent = DxcTableComponent;
    exports.DxcTableModule = DxcTableModule;
    exports.DxcTabsComponent = DxcTabsComponent;
    exports.DxcTabsModule = DxcTabsModule;
    exports.DxcTagComponent = DxcTagComponent;
    exports.DxcTagModule = DxcTagModule;
    exports.DxcTextInputComponent = DxcTextInputComponent;
    exports.DxcToggleComponent = DxcToggleComponent;
    exports.DxcUploadComponent = DxcUploadComponent;
    exports.DxcWizardComponent = DxcWizardComponent;
    exports.DxcWizardModule = DxcWizardModule;
    exports.HeaderOutlet = HeaderOutlet;
    exports.ScrollSpyModule = ScrollSpyModule;
    exports.TableDataSource = TableDataSource;
    exports.ThemeModule = ThemeModule;
    exports.ThemeService = ThemeService;
    exports.ɵa = ScrollSpyDirective;
    exports.ɵb = ThemeDirective;
    exports.ɵc = CssUtils;
    exports.ɵd = NumberDirective;
    exports.ɵe = DxcTabComponent;
    exports.ɵf = DxcDragAndDropComponent;
    exports.ɵg = DxcFilePreviewComponent;
    exports.ɵh = DxcFilesPreviewComponent;
    exports.ɵi = DxcUploadButtonsComponent;
    exports.ɵj = DxcFilesToUploadComponent;
    exports.ɵk = DxcTransactionsComponent;
    exports.ɵl = DxcTransactionComponent;
    exports.ɵm = DxcStepComponent;
    exports.ɵn = DXC_RESULTSET_TABLE;
    exports.ɵo = PaginationService;
    exports.ɵp = SortService;
    exports.ɵq = Ordering;

    Object.defineProperty(exports, '__esModule', { value: true });

})));
//# sourceMappingURL=dxc-ngx-cdk.umd.js.map
