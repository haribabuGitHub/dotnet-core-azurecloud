(function (global, factory) {
    typeof exports === 'object' && typeof module !== 'undefined' ? factory(exports, require('@angular/core'), require('@angular/common'), require('rxjs'), require('rxjs/operators'), require('emotion'), require('@angular/material'), require('@angular/platform-browser/animations'), require('@angular/forms'), require('moment'), require('ngx-mask'), require('vanilla-text-mask/dist/vanillaTextMask.js'), require('@angular/material-moment-adapter'), require('@angular/platform-browser'), require('util'), require('events')) :
    typeof define === 'function' && define.amd ? define('@diaas/dxc-ngx-cdk', ['exports', '@angular/core', '@angular/common', 'rxjs', 'rxjs/operators', 'emotion', '@angular/material', '@angular/platform-browser/animations', '@angular/forms', 'moment', 'ngx-mask', 'vanilla-text-mask/dist/vanillaTextMask.js', '@angular/material-moment-adapter', '@angular/platform-browser', 'util', 'events'], factory) :
    (global = global || self, factory((global.diaas = global.diaas || {}, global.diaas['dxc-ngx-cdk'] = {}), global.ng.core, global.ng.common, global.rxjs, global.rxjs.operators, global.emotion, global.ng.material, global.ng.platformBrowser.animations, global.ng.forms, global.momentImported, global.ngxMask, global.vanillaTextMask_js, global.ng['material-moment-adapter'], global.ng.platformBrowser, global.util, global.events));
}(this, (function (exports, core, common, rxjs, operators, emotion, material, animations, forms, momentImported, ngxMask, vanillaTextMask_js, materialMomentAdapter, platformBrowser, util, events) { 'use strict';

    /*! *****************************************************************************
    Copyright (c) Microsoft Corporation. All rights reserved.
    Licensed under the Apache License, Version 2.0 (the "License"); you may not use
    this file except in compliance with the License. You may obtain a copy of the
    License at http://www.apache.org/licenses/LICENSE-2.0

    THIS CODE IS PROVIDED ON AN *AS IS* BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
    KIND, EITHER EXPRESS OR IMPLIED, INCLUDING WITHOUT LIMITATION ANY IMPLIED
    WARRANTIES OR CONDITIONS OF TITLE, FITNESS FOR A PARTICULAR PURPOSE,
    MERCHANTABLITY OR NON-INFRINGEMENT.

    See the Apache Version 2.0 License for specific language governing permissions
    and limitations under the License.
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
        return new (P || (P = Promise))(function (resolve, reject) {
            function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
            function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
            function step(result) { result.done ? resolve(result.value) : new P(function (resolve) { resolve(result.value); }).then(fulfilled, rejected); }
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

    function __exportStar(m, exports) {
        for (var p in m) if (!exports.hasOwnProperty(p)) exports[p] = m[p];
    }

    function __values(o) {
        var m = typeof Symbol === "function" && o[Symbol.iterator], i = 0;
        if (m) return m.call(o);
        return {
            next: function () {
                if (o && i >= o.length) o = void 0;
                return { value: o && o[i++], done: !o };
            }
        };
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
     * Generated from: lib/theme/symbols.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var THEMES = new core.InjectionToken('THEMES');
    /** @type {?} */
    var ACTIVE_THEME = new core.InjectionToken('ACTIVE_THEME');
    /**
     * @record
     */
    function Theme() { }
    if (false) {
        /** @type {?} */
        Theme.prototype.name;
        /** @type {?} */
        Theme.prototype.properties;
    }
    /**
     * @record
     */
    function ThemeOptions() { }
    if (false) {
        /** @type {?} */
        ThemeOptions.prototype.themes;
        /** @type {?} */
        ThemeOptions.prototype.active;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/theme/theme.service.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var ThemeService = /** @class */ (function () {
        function ThemeService(themes, theme) {
            this.themes = themes;
            this.theme = theme;
            this.themeChange = new core.EventEmitter();
        }
        /**
         * @param {?} name
         * @return {?}
         */
        ThemeService.prototype.getTheme = /**
         * @param {?} name
         * @return {?}
         */
        function (name) {
            /** @type {?} */
            var theme = this.themes.find((/**
             * @param {?} t
             * @return {?}
             */
            function (t) { return t.name === name; }));
            if (!theme) {
                throw new Error("Theme not found: '" + name + "'");
            }
            return theme;
        };
        /**
         * @return {?}
         */
        ThemeService.prototype.getActiveTheme = /**
         * @return {?}
         */
        function () {
            return this.getTheme(this.theme);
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
            return this.getActiveTheme().properties[propName];
        };
        /**
         * @param {?} name
         * @return {?}
         */
        ThemeService.prototype.setTheme = /**
         * @param {?} name
         * @return {?}
         */
        function (name) {
            this.theme = name;
            this.themeChange.emit(this.getActiveTheme());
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
            this.themes.push(theme);
        };
        /**
         * @param {?} name
         * @param {?} properties
         * @return {?}
         */
        ThemeService.prototype.updateTheme = /**
         * @param {?} name
         * @param {?} properties
         * @return {?}
         */
        function (name, properties) {
            /** @type {?} */
            var theme = this.getTheme(name);
            theme.properties = __assign({}, theme.properties, properties);
            if (name === this.theme) {
                this.themeChange.emit(theme);
            }
        };
        ThemeService.decorators = [
            { type: core.Injectable }
        ];
        /** @nocollapse */
        ThemeService.ctorParameters = function () { return [
            { type: Array, decorators: [{ type: core.Inject, args: [THEMES,] }] },
            { type: String, decorators: [{ type: core.Inject, args: [ACTIVE_THEME,] }] }
        ]; };
        return ThemeService;
    }());
    if (false) {
        /** @type {?} */
        ThemeService.prototype.themeChange;
        /** @type {?} */
        ThemeService.prototype.themes;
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
            var _this = this;
            /** @type {?} */
            var active = this._themeService.getActiveTheme();
            if (active) {
                this.updateTheme(active);
            }
            this._themeService.themeChange
                .pipe(operators.takeUntil(this._destroy$))
                .subscribe((/**
             * @param {?} theme
             * @return {?}
             */
            function (theme) {
                _this.updateTheme(theme);
            }));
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
            var e_1, _a;
            for (var key in theme.properties) {
                this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
            }
            try {
                // remove old theme
                for (var _b = __values(this._themeService.theme), _c = _b.next(); !_c.done; _c = _b.next()) {
                    var name_1 = _c.value;
                    this._elementRef.nativeElement.classList.remove(name_1 + "-theme");
                }
            }
            catch (e_1_1) { e_1 = { error: e_1_1 }; }
            finally {
                try {
                    if (_c && !_c.done && (_a = _b.return)) _a.call(_b);
                }
                finally { if (e_1) throw e_1.error; }
            }
            // alias element with theme name
            this._elementRef.nativeElement.classList.add(theme.name + "-theme");
        };
        ThemeDirective.decorators = [
            { type: core.Directive, args: [{
                        selector: '[theme]'
                    },] }
        ];
        /** @nocollapse */
        ThemeDirective.ctorParameters = function () { return [
            { type: core.ElementRef },
            { type: ThemeService, decorators: [{ type: core.Inject, args: ['ThemeService',] }] }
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
        /**
         * @param {?} options
         * @return {?}
         */
        ThemeModule.forRoot = /**
         * @param {?} options
         * @return {?}
         */
        function (options) {
            return {
                ngModule: ThemeModule,
                providers: [
                    {
                        provide: THEMES,
                        useValue: options.themes
                    },
                    {
                        provide: ACTIVE_THEME,
                        useValue: options.active
                    }
                ]
            };
        };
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
            this.isExpanded = false;
            this.onClick = new core.EventEmitter();
            this.opened = false;
            this.isLight = true;
            this.isDark = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                margin: null,
                padding: null,
                disabled: false
            });
        }
        /**
         * @return {?}
         */
        DxcAccordionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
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
                this.opened = !this.opened;
                this.onClick.emit(this.opened);
            }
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
                        template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"isExpanded\">\r\n    <mat-expansion-panel-header (click) = \"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{-webkit-box-align:center;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-pack:end;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;-webkit-box-pack:end;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black);border:2px solid var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black);border:2px solid var(--lightGrey);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white);opacity:.5}"]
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
            isExpanded: [{ type: core.Input }],
            onClick: [{ type: core.Output }],
            theme: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            padding: [{ type: core.Input }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ['class.light',] }],
            isDark: [{ type: core.HostBinding, args: ['class.dark',] }]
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
        DxcAccordionComponent.prototype.isExpanded;
        /** @type {?} */
        DxcAccordionComponent.prototype.onClick;
        /** @type {?} */
        DxcAccordionComponent.prototype.theme;
        /** @type {?} */
        DxcAccordionComponent.prototype.opened;
        /** @type {?} */
        DxcAccordionComponent.prototype.margin;
        /** @type {?} */
        DxcAccordionComponent.prototype.padding;
        /** @type {?} */
        DxcAccordionComponent.prototype.className;
        /** @type {?} */
        DxcAccordionComponent.prototype.isLight;
        /** @type {?} */
        DxcAccordionComponent.prototype.isDark;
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
                        imports: [common.CommonModule, material.MatExpansionModule, material.MatIconModule, animations.BrowserAnimationsModule],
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
                        template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\" theme>\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host .alert{display:-webkit-box;display:flex}:host .alert.modal{width:100%;height:100%;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:-webkit-box;display:flex;-webkit-box-flex:1;flex-grow:1;overflow:hidden;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:-webkit-inline-box;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0}:host .container .alertHeader .closeIcon{display:-webkit-box;display:flex;-webkit-box-pack:end;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue)}:host .warningHeader{background-color:var(--lightYellow)}:host .errorHeader{background-color:var(--lightPink)}:host .confirmHeader{background-color:var(--lightGreen)}"]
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
     * Generated from: lib/theme/defaultTheme.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var defaultTheme = {
        name: 'default',
        properties: {
            '--black': '#000000',
            '--lightBlack': '#212121',
            '--white': '#FFFFFF',
            '--darkWhite': '#EEEEEE',
            '--yellow': '#FFED00',
            '--darkGrey': '#666666',
            '--lightGrey': '#D9D9D9',
            '--darkRed': '#D0011B',
            '--lightRed': '#FF6161',
            '--lightBlue': '#CEE0F5',
            '--lightYellow': '#FCF2BD',
            '--lightPink': '#F9CFCF',
            '--lightGreen': '#DBF1C4'
        }
    };

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/theme/index.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */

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
                        imports: [common.CommonModule, material.MatSnackBarModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })],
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
                smallplus: "120px",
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
            return emotion.css(templateObject_3$2 || (templateObject_3$2 = __makeTemplateObject(["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n\n      ", "\n      ", "\n      ", "\n      ", "\n    "], ["\n      display: ", ";\n      border-radius: 4px;\n      overflow: hidden;\n\n      ", "\n      ", "\n      ", "\n      ", "\n    "])), inputs.display, this.utils.getBoxShadow(inputs.shadowDepth), this.utils.getMargins(inputs.margin), this.utils.getPaddings(inputs.padding), this.calculateWidth(inputs));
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
                        template: "<button\r\n  theme\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow);color:var(--black)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black);color:var(--yellow)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow);color:var(--black)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black);color:var(--yellow)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack);color:var(--yellow)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white);background:0 0;border-color:var(--white);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white)}"]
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
                            material.MatIconModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
                return emotion.css(templateObject_1$5 || (templateObject_1$5 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--black);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--black);\n          color: white;\n          ",
                    "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                    "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                    ? this.utils.getBoxShadow("1")
                    : this.utils.getBoxShadow(0), !outlined
                    ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                    : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
            }
            else if (theme === "medium") {
                return emotion.css(templateObject_2$4 || (templateObject_2$4 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--lightBlack);\n          color: white;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--lightBlack);\n          color: white;\n          ",
                    "\n        }\n\n        mat-card.outlined {\n          border: solid white 2px;\n          color: white;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ",
                    "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "])), !outlined
                    ? this.utils.getBoxShadow("1")
                    : this.utils.getBoxShadow(0), !outlined
                    ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                    : this.utils.getBoxShadow("1"), this.getBorderOnHover(href));
            }
            else {
                return emotion.css(templateObject_3$4 || (templateObject_3$4 = __makeTemplateObject(["\n        mat-card {\n          background-color: var(--white);\n          color: black;\n          ", "\n        }\n\n        mat-card.outlined {\n          border: solid black 2px;\n          color: black;\n          max-width: 396px;\n          max-height: 216px;\n        }\n        mat-card:hover {\n          ", "\n        }\n        mat-card.outlined:hover {\n          ", "\n        }\n      "], ["\n        mat-card {\n          background-color: var(--white);\n          color: black;\n          ",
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
                return emotion.css(templateObject_6$2 || (templateObject_6$2 = __makeTemplateObject(["\n        border-color: var(--yellow);\n      "], ["\n        border-color: var(--yellow);\n      "])));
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
                        imports: [common.CommonModule, material.MatCardModule],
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
                size: "medium"
            });
            this.sizes = {
                small: "120px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.checkedChange = new core.EventEmitter();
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
         * @param {?} event
         * @return {?}
         */
        DxcCheckboxComponent.prototype.onValueChange = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.checkedChange.emit(event.checked);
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
            return emotion.css(templateObject_4$3 || (templateObject_4$3 = __makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "], ["\n      ", "\n      ",
                "\n      display: inline-flex;\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs.margin, inputs.size), this.setTextAlign(inputs.labelPosition));
        };
        DxcCheckboxComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-checkbox",
                        template: "<mat-checkbox\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onValueChange($event)\"\r\n  theme\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                        providers: [CssUtils],
                        styles: ["", ":host.light{display:-webkit-inline-box;display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:-webkit-inline-box;display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey)!important}"]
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
            checkedChange: [{ type: core.Output }],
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
        DxcCheckboxComponent.prototype.checkedChange;
        /** @type {?} */
        DxcCheckboxComponent.prototype.className;
        /** @type {?} */
        DxcCheckboxComponent.prototype.isLight;
        /** @type {?} */
        DxcCheckboxComponent.prototype.isDark;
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
                            material.MatCheckboxModule,
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
    /** @enum {number} */
    var Formats = {
        "MM/DD/YYYY": 0,
        "DD/MM/YYYY": 1,
        "YYYY/MM/DD": 2,
        "YYYY-MM-DD": 3,
        "DD-MM-YYYY": 4,
        "MM-DD-YYYY": 5,
        "DD.MM.YYYY": 6,
        "MM.DD.YYYY": 7,
        "YYYY.MM.DD": 8,
    };
    Formats[Formats["MM/DD/YYYY"]] = "MM/DD/YYYY";
    Formats[Formats["DD/MM/YYYY"]] = "DD/MM/YYYY";
    Formats[Formats["YYYY/MM/DD"]] = "YYYY/MM/DD";
    Formats[Formats["YYYY-MM-DD"]] = "YYYY-MM-DD";
    Formats[Formats["DD-MM-YYYY"]] = "DD-MM-YYYY";
    Formats[Formats["MM-DD-YYYY"]] = "MM-DD-YYYY";
    Formats[Formats["DD.MM.YYYY"]] = "DD.MM.YYYY";
    Formats[Formats["MM.DD.YYYY"]] = "MM.DD.YYYY";
    Formats[Formats["YYYY.MM.DD"]] = "YYYY.MM.DD";
    var DxcDateComponent = /** @class */ (function () {
        function DxcDateComponent(utils, datePipe) {
            this.utils = utils;
            this.datePipe = datePipe;
            this.onChange = new core.EventEmitter();
            this.onInputChange = new core.EventEmitter();
            this.isLight = true;
            this.isDark = false;
            this.isDisabled = false;
            this.defaultInputs = new rxjs.BehaviorSubject({
                min: null,
                max: null,
                value: null,
                theme: "light",
                invalid: false,
                disabled: false,
                disableRipple: false,
                required: false,
                assistiveText: null,
                iconSrc: null,
                name: null,
                id: null,
                format: "DD/MM/YYYY",
                showMask: true,
                label: null,
                margin: null,
                size: "medium"
            });
            this.matcher = new InvalidStateMatcher();
            this.formControl = new forms.FormControl();
            this.sizes = {
                medium: "240px",
                large: "480px",
                fillParent: "100%"
            };
        }
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            this.format =
                this.format != null
                    ? this.format.toUpperCase()
                    : this.defaultInputs.getValue().format;
            this.checkFormat();
            this.showValue = this.getTransformedValue();
            this.maskObject = { format: this.format, showMask: this.showMask };
            this.matcher.setInvalid(this.invalid);
            this.picker.openedStream.subscribe((/**
             * @return {?}
             */
            function () {
                _this.picker._datepickerInput["_dateFormats"].display.dateInput = _this.format.toUpperCase();
            }));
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
            this.isDisabled = this.disabled;
            this.format =
                this.format != null
                    ? this.format.toUpperCase()
                    : this.defaultInputs.getValue().format;
            this.showValue = this.getTransformedValue();
            this.maskObject = { format: this.format, showMask: this.showMask };
            this.matcher.setInvalid(this.invalid);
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
        DxcDateComponent.prototype.valueChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            /** @type {?} */
            var _dateValue = moment($event, this.format, true);
            if (_dateValue.isValid()) {
                this.value = $event;
                this.showValue = this.datePipe.transform(this.value, this.dateFormat());
                this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
            }
            else {
                this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
            }
        };
        /**
         * @param {?} $event
         * @return {?}
         */
        DxcDateComponent.prototype.dateInput = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onInputChange.emit($event.targetElement.value);
        };
        /**
         * @return {?}
         */
        DxcDateComponent.prototype.dateFormat = /**
         * @return {?}
         */
        function () {
            return this.format.toLowerCase().replace(/m/g, "M");
        };
        /**
         * Check the user format and throw an error if it is not compatible
         */
        /**
         * Check the user format and throw an error if it is not compatible
         * @private
         * @return {?}
         */
        DxcDateComponent.prototype.checkFormat = /**
         * Check the user format and throw an error if it is not compatible
         * @private
         * @return {?}
         */
        function () {
            /** @type {?} */
            var isFormatCorrect = Object.values(Formats).includes(this.format);
            if (!isFormatCorrect) {
                throw new Error("Invalid Date format");
            }
        };
        /**
         * @private
         * @return {?}
         */
        DxcDateComponent.prototype.getTransformedValue = /**
         * @private
         * @return {?}
         */
        function () {
            /** @type {?} */
            var value = this.datePipe.transform(this.value, this.dateFormat());
            return value !== undefined && value !== null ?
                new Date(value) : undefined;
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
            return emotion.css(templateObject_1$7 || (templateObject_1$7 = __makeTemplateObject(["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n      .mat-icon-button {\n        width: 33px;\n        height: 33px;\n        .mat-button-ripple {\n          width: 33px;\n          height: 33px;\n        }\n      }\n      .mat-form-field-suffix {\n        margin-right: 8px;\n      }\n\n      .mat-form-field {\n        ", "\n        ", "\n        line-height: unset;\n        &.form-field-should-float {\n          label {\n            color: black;\n          }\n        }\n      }\n\n      img {\n        width: 20px;\n        height: 20px;\n      }\n\n      .mat-form-field-wrapper {\n      }\n      .mat-datepicker-toggle-default-icon {\n        width: 20px !important;\n        height: 20px;\n      }\n      .mat-form-field-infix {\n      }\n      .mat-form-field-infix .mat-form-field-label-wrapper {\n        display: flex;\n        .mat-form-field-label {\n          flex-direction: row-reverse;\n          justify-content: flex-end;\n          display: flex !important;\n        }\n      }\n\n      .dxc-date-date-panel {\n        padding: 20px;\n        height: 314px;\n        width: 256px;\n\n        .mat-calendar-content {\n          height: 88%;\n        }\n        .mat-calendar-table {\n          height: 100%;\n        }\n        .mat-calendar-header {\n          color: black;\n          padding: 0px;\n          .mat-calendar-controls {\n            margin: 0px;\n          }\n          .mat-calendar-arrow {\n            margin-left: 8px;\n          }\n        }\n        div.mat-calendar-body-selected {\n          border-color: var(--black);\n          background: var(--black);\n          color: var(--yellow);\n        }\n        mat-month-view .mat-calendar-body-cell-content {\n          width: 28px;\n          height: 28px;\n        }\n        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n          &:hover {\n            background-color: var(--lightGrey) !important;\n          }\n          mat-multi-year-view .mat-calendar-body-cell-content,\n          mat-year-view .mat-calendar-body-cell-content {\n            width: 55px;\n            height: 33px;\n          }\n          .mat-calendar-period-button {\n            padding: 0px;\n            height: 34px;\n            width: 94px;\n            &:hover {\n              background: #00000012;\n            }\n          }\n        }\n      }\n    "], ["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n      .mat-icon-button {\n        width: 33px;\n        height: 33px;\n        .mat-button-ripple {\n          width: 33px;\n          height: 33px;\n        }\n      }\n      .mat-form-field-suffix {\n        margin-right: 8px;\n      }\n\n      .mat-form-field {\n        ", "\n        ", "\n        line-height: unset;\n        &.form-field-should-float {\n          label {\n            color: black;\n          }\n        }\n      }\n\n      img {\n        width: 20px;\n        height: 20px;\n      }\n\n      .mat-form-field-wrapper {\n      }\n      .mat-datepicker-toggle-default-icon {\n        width: 20px !important;\n        height: 20px;\n      }\n      .mat-form-field-infix {\n      }\n      .mat-form-field-infix .mat-form-field-label-wrapper {\n        display: flex;\n        .mat-form-field-label {\n          flex-direction: row-reverse;\n          justify-content: flex-end;\n          display: flex !important;\n        }\n      }\n\n      .dxc-date-date-panel {\n        padding: 20px;\n        height: 314px;\n        width: 256px;\n\n        .mat-calendar-content {\n          height: 88%;\n        }\n        .mat-calendar-table {\n          height: 100%;\n        }\n        .mat-calendar-header {\n          color: black;\n          padding: 0px;\n          .mat-calendar-controls {\n            margin: 0px;\n          }\n          .mat-calendar-arrow {\n            margin-left: 8px;\n          }\n        }\n        div.mat-calendar-body-selected {\n          border-color: var(--black);\n          background: var(--black);\n          color: var(--yellow);\n        }\n        mat-month-view .mat-calendar-body-cell-content {\n          width: 28px;\n          height: 28px;\n        }\n        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n          &:hover {\n            background-color: var(--lightGrey) !important;\n          }\n          mat-multi-year-view .mat-calendar-body-cell-content,\n          mat-year-view .mat-calendar-body-cell-content {\n            width: 55px;\n            height: 33px;\n          }\n          .mat-calendar-period-button {\n            padding: 0px;\n            height: 34px;\n            width: 94px;\n            &:hover {\n              background: #00000012;\n            }\n          }\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs));
        };
        DxcDateComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-date",
                        template: " <mat-form-field theme [class.disabled]=\"disabled\"> \r\n  <mat-label *ngIf=\"label && (showValue === null  || showValue === undefined)\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    [min]=\"min\"\r\n    [max]=\"max\"\r\n    [matDatepicker]=\"picker\"\r\n    [required]=\"required\"\r\n    [dxcMask]=\"maskObject\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (dateInput)=\"dateInput($event)\"\r\n    (dateChange)=\"valueChanged($event)\"\r\n    placeholder={{format}}\r\n    [(ngModel)] = \"showValue\"\r\n    (change)=\"valueChanged($event)\"\r\n  /> \r\n  <mat-datepicker-toggle matSuffix [for]=\"picker\">\r\n    <img *ngIf=\"iconSrc\" matDatepickerToggleIcon src=\"{{ iconSrc }}\" />\r\n  </mat-datepicker-toggle>\r\n  <mat-datepicker [panelClass]=\"'dxc-date-date-panel'\" #picker></mat-datepicker>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                        providers: [CssUtils, common.DatePipe],
                        styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white);color:var(--white)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::placeholder{color:var(--lightGrey)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcDateComponent.ctorParameters = function () { return [
            { type: CssUtils },
            { type: common.DatePipe }
        ]; };
        DxcDateComponent.propDecorators = {
            min: [{ type: core.Input }],
            max: [{ type: core.Input }],
            value: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            disableRipple: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            iconSrc: [{ type: core.Input }],
            name: [{ type: core.Input }],
            id: [{ type: core.Input }],
            format: [{ type: core.Input }],
            showMask: [{ type: core.Input }],
            label: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onChange: [{ type: core.Output }],
            onInputChange: [{ type: core.Output }],
            className: [{ type: core.HostBinding, args: ["class",] }],
            isLight: [{ type: core.HostBinding, args: ["class.dxc-light",] }],
            isDark: [{ type: core.HostBinding, args: ["class.dxc-dark",] }],
            isDisabled: [{ type: core.HostBinding, args: ["class.disabled",] }],
            picker: [{ type: core.ViewChild, args: ["picker", { static: true },] }]
        };
        return DxcDateComponent;
    }());
    if (false) {
        /** @type {?} */
        DxcDateComponent.prototype.min;
        /** @type {?} */
        DxcDateComponent.prototype.max;
        /** @type {?} */
        DxcDateComponent.prototype.value;
        /** @type {?} */
        DxcDateComponent.prototype.theme;
        /** @type {?} */
        DxcDateComponent.prototype.invalid;
        /** @type {?} */
        DxcDateComponent.prototype.disableRipple;
        /** @type {?} */
        DxcDateComponent.prototype.disabled;
        /** @type {?} */
        DxcDateComponent.prototype.required;
        /** @type {?} */
        DxcDateComponent.prototype.assistiveText;
        /** @type {?} */
        DxcDateComponent.prototype.iconSrc;
        /** @type {?} */
        DxcDateComponent.prototype.name;
        /** @type {?} */
        DxcDateComponent.prototype.id;
        /** @type {?} */
        DxcDateComponent.prototype.format;
        /** @type {?} */
        DxcDateComponent.prototype.showMask;
        /** @type {?} */
        DxcDateComponent.prototype.label;
        /** @type {?} */
        DxcDateComponent.prototype.margin;
        /** @type {?} */
        DxcDateComponent.prototype.size;
        /** @type {?} */
        DxcDateComponent.prototype.onChange;
        /** @type {?} */
        DxcDateComponent.prototype.onInputChange;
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
        DxcDateComponent.prototype.maskObject;
        /** @type {?} */
        DxcDateComponent.prototype.matcher;
        /** @type {?} */
        DxcDateComponent.prototype.formControl;
        /** @type {?} */
        DxcDateComponent.prototype.showValue;
        /** @type {?} */
        DxcDateComponent.prototype.picker;
        /** @type {?} */
        DxcDateComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype.utils;
        /**
         * @type {?}
         * @private
         */
        DxcDateComponent.prototype.datePipe;
    }
    /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    var /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    InvalidStateMatcher = /** @class */ (function () {
        function InvalidStateMatcher() {
            this.invalid = false;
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
    var templateObject_1$7;

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-date/dxc-mask.directive.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DXCMaskDirective = /** @class */ (function () {
        function DXCMaskDirective(element) {
            this.element = element;
            this.maskConfig = {
                mask: [],
                showMask: false,
                guide: true,
                placeholderChar: "_"
            };
        }
        /**
         * @return {?}
         */
        DXCMaskDirective.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.createRegExFromFormat();
            this.maskedInputController = vanillaTextMask_js.maskInput(__assign({ inputElement: this.element.nativeElement }, this.maskConfig));
        };
        /**
         * @return {?}
         */
        DXCMaskDirective.prototype.ngOnDestroy = /**
         * @return {?}
         */
        function () {
            this.maskedInputController.destroy();
        };
        /**
         * @return {?}
         */
        DXCMaskDirective.prototype.ngOnChanges = /**
         * @return {?}
         */
        function () {
            if (this.maskedInputController && this.element.nativeElement.value) {
                this.maskedInputController.textMaskInputElement.update(this.element.nativeElement.value);
            }
        };
        /**
         * @private
         * @return {?}
         */
        DXCMaskDirective.prototype.createRegExFromFormat = /**
         * @private
         * @return {?}
         */
        function () {
            this.maskConfig.showMask = this.dxcMask.showMask || false;
            for (var i = 0; i < this.dxcMask.format.length; i++) {
                if (this.dxcMask.format[i].toUpperCase() === this.dxcMask.format[i].toLowerCase()) {
                    this.maskConfig.mask.push(this.dxcMask.format[i]);
                }
                else {
                    this.maskConfig.mask.push(new RegExp("\\d"));
                }
            }
        };
        DXCMaskDirective.decorators = [
            { type: core.Directive, args: [{
                        selector: "[dxcMask]"
                    },] }
        ];
        /** @nocollapse */
        DXCMaskDirective.ctorParameters = function () { return [
            { type: core.ElementRef }
        ]; };
        DXCMaskDirective.propDecorators = {
            dxcMask: [{ type: core.Input }]
        };
        return DXCMaskDirective;
    }());
    if (false) {
        /** @type {?} */
        DXCMaskDirective.prototype.dxcMask;
        /**
         * @type {?}
         * @private
         */
        DXCMaskDirective.prototype.maskConfig;
        /** @type {?} */
        DXCMaskDirective.prototype.maskedInputController;
        /**
         * @type {?}
         * @private
         */
        DXCMaskDirective.prototype.element;
    }

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-date/dxc-date.module.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    /** @type {?} */
    var MY_FORMATS = {
        parse: {
            dateInput: "L"
        },
        display: {
            dateInput: "L",
            monthYearLabel: "MMM YYYY",
            dateA11yLabel: "L",
            monthYearA11yLabel: "MMMM YYYY"
        }
    };
    var DxcDateModule = /** @class */ (function () {
        function DxcDateModule() {
        }
        DxcDateModule.decorators = [
            { type: core.NgModule, args: [{
                        declarations: [DxcDateComponent, DXCMaskDirective],
                        imports: [
                            common.CommonModule,
                            material.MatDatepickerModule,
                            material.MatNativeDateModule,
                            material.MatInputModule,
                            material.MatNativeDateModule,
                            materialMomentAdapter.MatMomentDateModule,
                            material.MatFormFieldModule,
                            forms.ReactiveFormsModule,
                            forms.FormsModule,
                            ngxMask.NgxMaskModule.forRoot(),
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
                        ],
                        providers: [
                            { provide: material.DateAdapter, useClass: materialMomentAdapter.MomentDateAdapter, deps: [material.MAT_DATE_LOCALE] },
                            { provide: material.MAT_DATE_FORMATS, useValue: MY_FORMATS },
                            common.DatePipe
                        ],
                        exports: [DxcDateComponent]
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
            this.utils = utils;
            this.onCloseClick = new core.EventEmitter();
            this.onBackgroundClick = new core.EventEmitter();
            this.defaultInputs = new rxjs.BehaviorSubject({
                overlay: true,
                isCloseVisible: true,
                padding: null
            });
        }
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
        DxcDialogComponent.prototype.onBackgroundClickHandler = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.onBackgroundClick.emit($event);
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
            return emotion.css(templateObject_5$3 || (templateObject_5$3 = __makeTemplateObject(["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "], ["\n      .dialog {\n        position: fixed;\n        z-index: 3300;\n        right: 0px;\n        bottom: 0px;\n        top: 0px;\n        left: 0px;\n        .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ",
                "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        .container {\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          height: 100%;\n          outline: none;\n          opacity: 1;\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n          .dialogContainer {\n            overflow: unset;\n            max-width: 80%;\n            min-width: 800px;\n            ", "\n            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;\n            ", "\n            display: flex;\n            max-height: calc(100% - 96px);\n            flex-direction: column;\n            margin: 48px;\n            position: relative;\n            overflow-y: auto;\n            border-radius: 4px;\n            color: rgba(0, 0, 0, 0.87);\n            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n            background-color: var(--white);\n            .closeIcon {\n              display: flex;\n              justify-content: flex-end;\n              position: absolute;\n              top: 20px;\n              right: 20px;\n              svg {\n                cursor: pointer;\n                width: 34px;\n                height: 34px;\n              }\n            }\n            .content {\n              overflow-y: auto;\n              &::-webkit-scrollbar {\n                width: 3px;\n              }\n              &::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              &::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar {\n                width: 3px;\n              }\n              ::-webkit-scrollbar-track {\n                background-color: var(--lightGrey);\n                border-radius: 3px;\n              }\n              ::-webkit-scrollbar-thumb {\n                background-color: var(--darkGrey);\n                border-radius: 3px;\n              }\n            }\n          }\n        }\n      }\n    "])), inputs.overlay
                ? emotion.css(templateObject_1$8 || (templateObject_1$8 = __makeTemplateObject(["\n                background-color: rgba(0, 0, 0, 0.7);\n              "], ["\n                background-color: rgba(0, 0, 0, 0.7);\n              "]))) : emotion.css(templateObject_2$6 || (templateObject_2$6 = __makeTemplateObject(["\n                background-color: transparent;\n              "], ["\n                background-color: transparent;\n              "]))), inputs.isCloseVisible ? emotion.css(templateObject_3$6 || (templateObject_3$6 = __makeTemplateObject(["min-height: 72px;"], ["min-height: 72px;"]))) : emotion.css(templateObject_4$4 || (templateObject_4$4 = __makeTemplateObject([""], [""]))), this.utils.getPaddings(inputs.padding));
        };
        DxcDialogComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-dialog",
                        template: "<div theme class=\"dialog\">\r\n  <div class=\"backOverlay\" (click) = \"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\"></div>\r\n  <div class=\"container\">\r\n    <div class=\"dialogContainer\">\r\n      <span class=\"closeIcon\" *ngIf=\"isCloseVisible\" (click) = \"onCloseHandler($event)\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n          />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n      <div class=\"content\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
        DxcDialogComponent.prototype.padding;
        /** @type {?} */
        DxcDialogComponent.prototype.onCloseClick;
        /** @type {?} */
        DxcDialogComponent.prototype.onBackgroundClick;
        /** @type {?} */
        DxcDialogComponent.prototype.className;
        /** @type {?} */
        DxcDialogComponent.prototype.defaultInputs;
        /**
         * @type {?}
         * @private
         */
        DxcDialogComponent.prototype.utils;
    }
    var templateObject_1$8, templateObject_2$6, templateObject_3$6, templateObject_4$4, templateObject_5$3;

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
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            this.selectOption = new core.EventEmitter();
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
                padding: null,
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
                backgroundColor = "var(--white)";
                borderColor = "var(--black)";
                color = "var(--black)";
            }
            else if (theme === "light" && mode === "basic") {
                backgroundColor = "var(--black)";
                borderColor = "var(--white)";
                color = "var(--white)";
            }
            else if (theme === "dark" && mode === "outlined") {
                backgroundColor = "var(--black)";
                borderColor = "var(--white)";
                color = "var(--white)";
            }
            else if (theme === "dark" && mode === "basic") {
                backgroundColor = "var(--white)";
                borderColor = "var(--white)";
                color = "var(--black)";
            }
            else {
                backgroundColor = "var(--white)";
                borderColor = "var(--black)";
                color = "var(--black)";
            }
            return emotion.css(templateObject_1$9 || (templateObject_1$9 = __makeTemplateObject(["\n      background-color: ", ";\n      border-color: ", ";\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n      }\n    "], ["\n      background-color: ", ";\n      border-color: ", ";\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n      }\n    "])), backgroundColor, borderColor, mode === "outlined" ? "-2px" : "2px", color);
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.getStylesForDarkTheme = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_2$7 || (templateObject_2$7 = __makeTemplateObject(["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey);\n        }\n      }\n    "], ["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey);\n        }\n      }\n    "])), this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode));
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.getStylesForLightTheme = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_3$7 || (templateObject_3$7 = __makeTemplateObject(["\n      background-color: var(--black);\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite);\n          color: var(--black);\n        }\n        &:active {\n          background: var(--lightGrey);\n        }\n      }\n      &.basic {\n        background-color: var(--black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white);\n            &:hover {\n              background: var(--darkWhite);\n              color: var(--black);\n            }\n            &:active {\n              background: var(--lightGrey);\n              color: var(--black);\n            }\n          }\n        }\n      }\n    "], ["\n      background-color: var(--black);\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite);\n          color: var(--black);\n        }\n        &:active {\n          background: var(--lightGrey);\n        }\n      }\n      &.basic {\n        background-color: var(--black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white);\n            &:hover {\n              background: var(--darkWhite);\n              color: var(--black);\n            }\n            &:active {\n              background: var(--lightGrey);\n              color: var(--black);\n            }\n          }\n        }\n      }\n    "])), this.width, this.mode === 'outlined' ? '2px solid' : 'none', this.getBackgroundColorBaseOnModeAndTheme("light", this.mode));
        };
        /**
         * @return {?}
         */
        DxcDropdownComponent.prototype.setWidth = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_4$5 || (templateObject_4$5 = __makeTemplateObject(["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width:", "px;\n\n      }\n    "], ["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width:", "px;\n\n      }\n    "])), this.getStylesForTheme(this.theme), this.width);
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
            return emotion.css(templateObject_5$4 || (templateObject_5$4 = __makeTemplateObject(["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "], ["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "])), this.mode === "outlined" ? "2px solid" : "transparent", this.theme === "dark" ? "white" : "black", this.getStylesForTheme(this.theme), this.width, this.width, this.calculateWidth(inputs), this.sizes[inputs.size]);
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
            this.selectOption.emit(option.value);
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
            return emotion.css(templateObject_8$3 || (templateObject_8$3 = __makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        ", "\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        ", "\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.calculateWidth(inputs), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
        };
        DxcDropdownComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-dropdown",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        template: "<button\r\n#dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\"\r\n>\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \"\r\n>\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\"\r\n  >\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                        providers: [CssUtils],
                        styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-align:center;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white) 0 0 no-repeat padding-box;border:2px solid var(--black)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite)}:host.dxc-light .menu-buttom-label{color:var(--black)}:host.dxc-light .arrow-down{border-top:5px solid var(--black)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black)}:host.dxc-light button.mat-button.basic{background-color:var(--black);color:var(--white);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite);color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey);color:var(--black)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white);background:var(--black)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack)}:host.dxc-dark .menu-buttom-label{color:var(--white)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white)}:host.dxc-dark button.mat-button.basic{background-color:var(--white);color:var(--black);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black);background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white);background:var(--darkGrey)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black)}"]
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
            selectOption: [{ type: core.Output }],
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
        DxcDropdownComponent.prototype.selectOption;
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
    var templateObject_1$9, templateObject_2$7, templateObject_3$7, templateObject_4$5, templateObject_5$4, templateObject_6$3, templateObject_7$3, templateObject_8$3;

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
                        imports: [common.CommonModule, material.MatMenuModule, material.MatButtonModule],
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
            this.footerHeaderStyle = emotion.css(templateObject_1$a || (templateObject_1$a = __makeTemplateObject(["\n    display: flex;\n    justify-content: space-between;\n  "], ["\n    display: flex;\n    justify-content: space-between;\n  "])));
            this.socialIconsStyle = emotion.css(templateObject_2$8 || (templateObject_2$8 = __makeTemplateObject(["\n    display: flex;\n    align-items: center;\n  "], ["\n    display: flex;\n    align-items: center;\n  "])));
            this.socialIconStyle = emotion.css(templateObject_3$8 || (templateObject_3$8 = __makeTemplateObject(["\n    display: inline-flex;\n  "], ["\n    display: inline-flex;\n  "])));
            this.socialIconImageStyle = emotion.css(templateObject_4$6 || (templateObject_4$6 = __makeTemplateObject(["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "], ["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "])));
            this.socialLinksStyle = emotion.css(templateObject_5$5 || (templateObject_5$5 = __makeTemplateObject(["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "], ["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "])));
            this.bottomLinkStyle = emotion.css(templateObject_6$4 || (templateObject_6$4 = __makeTemplateObject(["\n    text-decoration: none;\n    color: var(--white);\n    font-size: 12px;\n  "], ["\n    text-decoration: none;\n    color: var(--white);\n    font-size: 12px;\n  "])));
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
            return emotion.css(templateObject_7$4 || (templateObject_7$4 = __makeTemplateObject(["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black);\n      ", "\n    "], ["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black);\n      ", "\n    "])), responsive ? "20px" : "20px 60px 20px 20px", this.utils.getTopMargin(input.margin));
        };
        /**
         * @return {?}
         */
        DxcFooterComponent.prototype.setFooterHeaderStyle = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_8$4 || (templateObject_8$4 = __makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n    "], ["\n      display: flex;\n      justify-content: space-between;\n    "])));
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
            return emotion.css(templateObject_9$2 || (templateObject_9$2 = __makeTemplateObject(["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "], ["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "])), this.utils.getPaddings(inputs.padding));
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
            return emotion.css(templateObject_10$2 || (templateObject_10$2 = __makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white);\n          font-size: 12px;\n        }\n      }\n    "], ["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white);\n          font-size: 12px;\n        }\n      }\n    "])), responsive ? "column" : "row", responsive ? "center" : "flex-end", responsive ? "100%" : "40%", responsive ? "100%" : "40%", responsive ? "center" : "right", responsive ? "100%" : "60%", responsive ? "100%" : "60%", responsive ? "center" : "", responsive ? "40px 0 40px 0" : "");
        };
        DxcFooterComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-footer",
                        template: "<div theme [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [".defaultImgLogo{content:url(../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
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
    var templateObject_1$a, templateObject_2$8, templateObject_3$8, templateObject_4$6, templateObject_5$5, templateObject_6$4, templateObject_7$4, templateObject_8$4, templateObject_9$2, templateObject_10$2;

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
                        imports: [common.CommonModule, material.MatToolbarModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })],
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
                ? emotion.css(templateObject_1$b || (templateObject_1$b = __makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin]) : margin && margin !== null
                ? emotion.css(templateObject_2$9 || (templateObject_2$9 = __makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin["bottom"]]) : emotion.css(templateObject_3$9 || (templateObject_3$9 = __makeTemplateObject(["\n          margin-bottom: 0px;\n        "], ["\n          margin-bottom: 0px;\n        "])));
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
                return emotion.css(templateObject_5$6 || (templateObject_5$6 = __makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--black);\n          color: var(--white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white);\n            color: var(--black);\n          }\n          border-bottom: 2px solid var(--black);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--black);\n          color: var(--white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white);\n            color: var(--black);\n          }\n          border-bottom: 2px solid var(--black);\n        }\n      "])));
            }
            else {
                return emotion.css(templateObject_6$5 || (templateObject_6$5 = __makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--white);\n          color: var(--black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black);\n            color: var(--white);\n          }\n          border-bottom: 2px solid var(--white);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--white);\n          color: var(--black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black);\n            color: var(--white);\n          }\n          border-bottom: 2px solid var(--white);\n        }\n      "])));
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
                ? "var(--lightGrey)"
                : "var(--darkGrey)", (inputs.theme === "light" && inputs.underline) ||
                (inputs.theme === "dark" && !inputs.underline)
                ? "var(--black)"
                : "var(--white)", inputs.isMenuVisible ? "visible" : "hidden", inputs.isMenuVisible ? "1" : "0", inputs.innerWidth <= responsiveSizes.mobileLarge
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
            return emotion.css(templateObject_8$5 || (templateObject_8$5 = __makeTemplateObject(["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black);\n      width: ", ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "], ["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black);\n      width: ",
                ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "])), inputs.innerWidth <= responsiveSizes.laptop &&
                inputs.innerWidth > responsiveSizes.mobileLarge
                ? "calc(60vw - 40px)"
                : "calc(100vw - 40px)", this.checkMenuVisible(inputs.isMenuVisible));
        };
        DxcHeaderComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-header",
                        template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\" theme>\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div theme [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n    <!-- <ng-container *ngTemplateOutlet=\"contentTpl\"></ng-container> -->\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n<!-- <ng-template #contentTpl><ng-content></ng-content></ng-template> -->\r\n",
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
    var templateObject_1$b, templateObject_2$9, templateObject_3$9, templateObject_4$7, templateObject_5$6, templateObject_6$5, templateObject_7$5, templateObject_8$5;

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
                            material.MatToolbarModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            return emotion.css(templateObject_1$c || (templateObject_1$c = __makeTemplateObject(["\n      div {\n        ", "\n      }  \n\n      table {\n        border-collapse: collapse;\n        width: 100%;\n      \n        & tr {\n          border-bottom: 1px solid var(--lightGrey);\n        }\n\n        & td {\n          color: var(--darkGrey);\n          min-height: 48px;\n        }\n\n        & th {\n          padding: 16px 20px 16px 40px;\n          min-height: 60px;\n        }\n\n        & td {\n          padding: 14px 20px 12px 40px;\n        }\n\n        & th {\n          text-align: left;\n          text-transform: uppercase;\n          font-size: 14px;\n          font-weight: 100;\n          background-color: var(--black);\n          color: var(--white);\n        }\n\n        & th:first-child {\n          border-radius: 4px 0px 0px 0px;\n        }\n\n        & th:nth-child(3) {\n          border-radius: 0px 4px 0px 0px;\n        }\n\n      }\n    "], ["\n      div {\n        ", "\n      }  \n\n      table {\n        border-collapse: collapse;\n        width: 100%;\n      \n        & tr {\n          border-bottom: 1px solid var(--lightGrey);\n        }\n\n        & td {\n          color: var(--darkGrey);\n          min-height: 48px;\n        }\n\n        & th {\n          padding: 16px 20px 16px 40px;\n          min-height: 60px;\n        }\n\n        & td {\n          padding: 14px 20px 12px 40px;\n        }\n\n        & th {\n          text-align: left;\n          text-transform: uppercase;\n          font-size: 14px;\n          font-weight: 100;\n          background-color: var(--black);\n          color: var(--white);\n        }\n\n        & th:first-child {\n          border-radius: 4px 0px 0px 0px;\n        }\n\n        & th:nth-child(3) {\n          border-radius: 0px 4px 0px 0px;\n        }\n\n      }\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcTableComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-table",
                        template: "<div>\r\n    <table theme>\r\n        <ng-content></ng-content>\r\n    </table>\r\n</div>",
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
    var templateObject_1$c;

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
                            material.MatIconModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            this.tagLabel = emotion.css(templateObject_1$d || (templateObject_1$d = __makeTemplateObject(["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "], ["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "])));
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
            this.styledLink = this.getStyledLink();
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
         * @return {?}
         */
        DxcTagComponent.prototype.getStyledLink = /**
         * @return {?}
         */
        function () {
            return emotion.css(templateObject_2$a || (templateObject_2$a = __makeTemplateObject(["text-decoration: none"], ["text-decoration: none"])));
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
            return emotion.css(templateObject_5$7 || (templateObject_5$7 = __makeTemplateObject(["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "], ["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "])), this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined) ? emotion.css(templateObject_3$a || (templateObject_3$a = __makeTemplateObject(["cursor: pointer"], ["cursor: pointer"]))) : emotion.css(templateObject_4$8 || (templateObject_4$8 = __makeTemplateObject(["cursor: unset"], ["cursor: unset"]))), this.utils.getMargins(input.margin));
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
            return emotion.css(templateObject_11$1 || (templateObject_11$1 = __makeTemplateObject(["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "], ["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "])), input.iconBgColor ? emotion.css(templateObject_9$3 || (templateObject_9$3 = __makeTemplateObject(["background:  ", ""], ["background:  ", ""])), input.iconBgColor) : emotion.css(templateObject_10$3 || (templateObject_10$3 = __makeTemplateObject(["background:black"], ["background:black"]))));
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
    var templateObject_1$d, templateObject_2$a, templateObject_3$a, templateObject_4$8, templateObject_5$7, templateObject_6$6, templateObject_7$6, templateObject_8$6, templateObject_9$3, templateObject_10$3, templateObject_11$1;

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
                            DxcBoxModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            return emotion.css(templateObject_3$b || (templateObject_3$b = __makeTemplateObject(["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "], ["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ",
                "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "])), this.utils.getMargins(inputs.margin), inputs.overlay
                ? emotion.css(templateObject_1$e || (templateObject_1$e = __makeTemplateObject(["\n                background-color: rgba(0, 0, 0, 0.7);\n              "], ["\n                background-color: rgba(0, 0, 0, 0.7);\n              "]))) : emotion.css(templateObject_2$b || (templateObject_2$b = __makeTemplateObject(["\n                background-color: transparent;\n              "], ["\n                background-color: transparent;\n              "]))));
        };
        DxcProgressbarComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-progressbar",
                        template: "<div class=\"progressContainer\" theme [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;top:0;left:0;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:fixed;z-index:3120;display:-webkit-box;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:-webkit-box;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:-webkit-inline-box;display:inline-flex;-webkit-box-pack:end;justify-content:flex-end;width:5%}", ":host.light{color:var(--white)}:host.light .notOverlayed{color:var(--black)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white)}:host.dark .notOverlayed{color:var(--white)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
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
    var templateObject_1$e, templateObject_2$b, templateObject_3$b;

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
                        imports: [common.CommonModule, material.MatProgressBarModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })],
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
                size: "medium"
            });
            this.sizes = {
                small: "120px",
                medium: "240px",
                large: "480px",
                fillParent: "100%",
                fitContent: "unset"
            };
            this.checkedChange = new core.EventEmitter();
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
            return emotion.css(templateObject_1$f || (templateObject_1$f = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
        };
        /**
         * @return {?}
         */
        DxcRadioComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcRadioComponent.prototype.onChange = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.checkedChange.emit(event.source.checked);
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
                return emotion.css(templateObject_2$c || (templateObject_2$c = __makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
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
                ? emotion.css(templateObject_3$c || (templateObject_3$c = __makeTemplateObject(["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : inputs.labelPosition === "before"
                ? emotion.css(templateObject_4$9 || (templateObject_4$9 = __makeTemplateObject(["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : emotion.css(templateObject_5$8 || (templateObject_5$8 = __makeTemplateObject([""], [""]))));
        };
        DxcRadioComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-radio",
                        template: "<mat-radio-button\r\n  theme\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"checked\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light{display:-webkit-inline-box;display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:-webkit-inline-box;display:inline-flex;-webkit-box-align:center;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow);background-color:var(--yellow)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey)}"]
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
            checkedChange: [{ type: core.Output }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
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
        DxcRadioComponent.prototype.checkedChange;
        /** @type {?} */
        DxcRadioComponent.prototype.margin;
        /** @type {?} */
        DxcRadioComponent.prototype.size;
        /** @type {?} */
        DxcRadioComponent.prototype.className;
        /** @type {?} */
        DxcRadioComponent.prototype.isLight;
        /** @type {?} */
        DxcRadioComponent.prototype.isDark;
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
    var templateObject_1$f, templateObject_2$c, templateObject_3$c, templateObject_4$9, templateObject_5$8, templateObject_6$7;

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
                            platformBrowser.BrowserModule,
                            forms.FormsModule,
                            material.MatRadioModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            this.size = "medium";
            this.valueChange = new core.EventEmitter();
            this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
            //Auxiliar property used to get iconSRC for several values
            this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
            //The value is not the correct valur to display. Use label instead
            this.defaultInputs = new rxjs.BehaviorSubject({
                theme: "light",
                multiple: false,
                disableRipple: true,
                disabled: false,
                required: false,
                iconPosition: "before",
                label: "",
                size: "medium"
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
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
            if (this.value) {
                this.getIconAndLabelByValue(this.value);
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
            this.getIconAndLabelByValue(this.value);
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
            this.value = $event.value;
            this.getIconAndLabelByValue(this.value);
            this.valueChange.emit(this.value);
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
                function (option) { return option.iconSrc && !option.label; }));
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
            this.iconsToShow = [];
            this.labeltoShow = [];
            /** @type {?} */
            var multipleValue = util.isArray(value) ? value : [value];
            multipleValue.map((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (_this.options[value - 1]) {
                    _this.iconsToShow.push(_this.options[value - 1].iconSrc);
                    _this.labeltoShow.push(_this.options[value - 1].label);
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
            return emotion.css(templateObject_1$g || (templateObject_1$g = __makeTemplateObject(["\n      ", "\n      ", "\n    "], ["\n      ", "\n      ", "\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs));
        };
        DxcSelectComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-select",
                        template: "<mat-form-field theme>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select\r\n    theme\r\n    disableOptionCentering\r\n    [panelClass]=\"\r\n      onlyHasIcons && !multiple\r\n        ? 'dxc-panel-select-class panel-icons'\r\n        : !onlyHasIcons && multiple\r\n        ? 'dxc-panel-select-class multiple'\r\n        : onlyHasIcons && multiple ? 'dxc-panel-select-class panel-icons multiple' : 'dxc-panel-select-class'\r\n    \"\r\n    (selectionChange)=\"valueChanged($event)\"\r\n    [disableRipple]=\"disableRipple\"\r\n    [required]=\"required\"\r\n    [disabled]=\"disabled\"\r\n    [multiple]=\"multiple\"\r\n    [value]=\"value\"\r\n  >\r\n    <mat-select-trigger theme>\r\n      <ng-container *ngIf=\"value && onlyHasIcons\">\r\n        <div *ngFor=\"let icon of iconsToShow\">\r\n          <img src=\"{{ icon }}\" />\r\n        </div>\r\n      </ng-container>\r\n\r\n      <div\r\n        *ngIf=\"value && !onlyHasIcons\"\r\n        [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n      >\r\n        <img *ngIf=\"iconsToShow[0] && !this.multiple && iconsToShow.length === 1\" src=\"{{ iconsToShow[0] }}\" />\r\n        <span>{{ labeltoShow }}</span>\r\n    </div>\r\n    </mat-select-trigger>\r\n\r\n    <mat-option\r\n      theme\r\n      *ngFor=\"let option of options; index as i\"\r\n      value=\"{{ option.value }}\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    >\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{value}}\" />\r\n</mat-form-field>\r\n",
                        providers: [CssUtils],
                        styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;-webkit-box-align:center;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey)}:host mat-select-trigger{display:-webkit-box;display:flex}:host mat-select-trigger div{display:-webkit-box;display:flex}:host mat-select-trigger div.icon-after{-webkit-box-pack:end;justify-content:flex-end;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:-webkit-box;display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-pack:end;justify-content:flex-end;display:-webkit-box!important;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}::ng-deep .cdk-overlay-pane{-webkit-transform:translateX(0)!important;transform:translateX(0)!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey)}"]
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
            valueChange: [{ type: core.Output }]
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
        DxcSelectComponent.prototype.valueChange;
        /** @type {?} */
        DxcSelectComponent.prototype.iconsToShow;
        /** @type {?} */
        DxcSelectComponent.prototype.labeltoShow;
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
    var templateObject_1$g;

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
                            material.MatFormFieldModule,
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            this.showLimitsValues = false;
            this.showInput = false;
            this.value = 0;
            this.theme = "light";
            this.dragEnd = new core.EventEmitter();
            this.valueChange = new core.EventEmitter();
            this.inputBlur = new core.EventEmitter();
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
        /**
         * @return {?}
         */
        DxcSliderComponent.prototype.ngOnInit = /**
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
            var newValue;
            if ($event.target) {
                newValue = $event.target.value;
            }
            else {
                newValue = $event.value;
            }
            if (newValue > this.maxValue) {
                newValue = this.maxValue;
            }
            if (newValue < this.minValue) {
                newValue = this.minValue;
            }
            this.value = newValue;
            this.input.nativeElement.value = newValue;
            this.valueChange.emit(newValue);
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
            this.dragEnd.emit(this.value || this.input.nativeElement.value);
        };
        /**
         *Executed when input lost the focus
         */
        /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        DxcSliderComponent.prototype.onBlur = /**
         * Executed when input lost the focus
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.inputBlur.emit($event.target.value);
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
            return emotion.css(templateObject_1$h || (templateObject_1$h = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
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
            return emotion.css(templateObject_2$d || (templateObject_2$d = __makeTemplateObject(["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n      mat-form-field {\n        width: 42px;\n        margin-left: 15px;\n        &.mat-form-field-disabled {\n          opacity: 0.54;\n        }\n\n        .mat-form-field-infix {\n          padding: 0px;\n          border-top-width: 0px;\n        }\n      }\n\n      span,\n      input {\n        font-size: 16px;\n      }\n    "], ["\n      display: flex;\n      align-items: center;\n      ", "\n      ", "\n      &.disabled {\n        cursor: not-allowed;\n        input {\n          cursor: not-allowed;\n        }\n      }\n      .disabled-span {\n        opacity: 0.54;\n      }\n      mat-slider {\n        flex-grow: 1;\n\n        .mat-slider-ticks-container {\n          height: 4px;\n          top: -1px;\n        }\n        .mat-slider-track-wrapper,\n        .mat-slider-track-background,\n        .mat-slider-wrapper {\n          height: 1px;\n          background-color: var(--lightGrey);\n        }\n        .mat-slider-track-background {\n          opacity: 0.54;\n        }\n\n        &:not(.mat-slider-disabled) {\n          &.mat-slider-sliding {\n            .mat-slider-thumb {\n              cursor: grabbing;\n              transform: scale(1);\n            }\n          }\n          &.cdk-focused:not(.mat-slider-sliding) {\n            .mat-slider-thumb {\n              transform: scale(0.7);\n            }\n            .mat-slider-focus-ring {\n              transform: scale(1.4);\n            }\n          }\n          &.mat-slider-has-ticks {\n            .mat-slider-ticks {\n              opacity: 1 !important;\n            }\n          }\n        }\n\n        &.mat-slider-disabled {\n          .mat-slider-thumb {\n            transform: scale(0.7) !important;\n          }\n        }\n      }\n      mat-form-field {\n        width: 42px;\n        margin-left: 15px;\n        &.mat-form-field-disabled {\n          opacity: 0.54;\n        }\n\n        .mat-form-field-infix {\n          padding: 0px;\n          border-top-width: 0px;\n        }\n      }\n\n      span,\n      input {\n        font-size: 16px;\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
        };
        DxcSliderComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-slider",
                        template: "<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ minValue }}</span>\r\n<mat-slider\r\n  theme\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value] =\"value\"\r\n  [tickInterval] = \"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ maxValue }}</span>\r\n<mat-form-field [appearance]=\"'standard'\" [style.display]=\"showInput ? 'block' : 'none'\" [class.required] = \"required\">\r\n  <input\r\n    matInput\r\n    #input\r\n    [type] = \"'number'\"\r\n    [max] = \"maxValue\"\r\n    [min] = \"minValue\"\r\n    (input) = \"valueChanged($event)\"\r\n    (blur) = \"onBlur($event)\"\r\n    [name]=\"name\"\r\n    [value] =\"value\"\r\n    [disabled]=\"disabled\"\r\n    [required]=\"required\" \r\n  />\r\n</mat-form-field>\r\n",
                        providers: [CssUtils],
                        styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7)!important;transform:scale(.7)!important;border-color:var(--lightGrey)!important;background-color:var(--lightGrey)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7);transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{-webkit-transform:scale(1.4);transform:scale(1.4);opacity:.3;background-color:var(--white)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}"]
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
            value: [{ type: core.Input }],
            theme: [{ type: core.Input }],
            name: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            dragEnd: [{ type: core.Output }],
            valueChange: [{ type: core.Output }],
            inputBlur: [{ type: core.Output }],
            input: [{ type: core.ViewChild, args: ["input", { static: true },] }]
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
        /** @type {?} */
        DxcSliderComponent.prototype.showLimitsValues;
        /** @type {?} */
        DxcSliderComponent.prototype.showInput;
        /** @type {?} */
        DxcSliderComponent.prototype.value;
        /** @type {?} */
        DxcSliderComponent.prototype.theme;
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
        DxcSliderComponent.prototype.dragEnd;
        /** @type {?} */
        DxcSliderComponent.prototype.valueChange;
        /** @type {?} */
        DxcSliderComponent.prototype.inputBlur;
        /** @type {?} */
        DxcSliderComponent.prototype.input;
        /** @type {?} */
        DxcSliderComponent.prototype.tickInterval;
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
    var templateObject_1$h, templateObject_2$d;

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
                            material.MatInputModule,
                            material.MatFormFieldModule,
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            return emotion.css(templateObject_1$i || (templateObject_1$i = __makeTemplateObject(["\n      ", "\n    "], ["\n      ", "\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcSpinnerComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-spinner",
                        template: "<div theme class=\"spinnerContainer\" [ngClass] = \"{'overlayed': mode === 'overlay', 'smaller': mode === 'small', 'larger': mode === 'large'}\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    *ngIf=\"mode === 'overlay'\"\r\n  ></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode!=='small'\" [ngClass]=\"{'notOverlayed': mode !== 'overlay'}\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{label}}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">{{ value }}%</p>\r\n  </div>\r\n</div>\r\n",
                        providers: [CssUtils],
                        styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;width:100vw;display:-webkit-box;display:flex;position:fixed;top:0;left:0;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;z-index:312}:host .spinnerContainer{height:inherit;width:inherit;position:relative;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center}:host .spinnerContainer .backOverlay{width:100vw;height:100vh;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);position:fixed;top:0;left:0}:host .spinnerContainer.overlayed{width:140px;height:140px}:host .spinnerContainer.notOverlayed{height:auto;width:auto;position:fixed;top:0;left:0;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep svg{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{position:absolute;margin:0 auto;display:block;width:110px;font-size:12px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{width:100%;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;text-align:center;text-transform:uppercase}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}", ":host.light .spinnerContainer .backOverlay{background-color:#000000b3}:host.light .spinnerContainer .labelsContainer{color:var(--white)}:host.light .spinnerContainer .labelsContainer.notOverlayed{color:var(--black)}:host.light .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.light .mat-progress-spinner.spinner ::ng-deep circle,:host.light .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}", ":host.dark .spinnerContainer .backOverlay{background-color:#000000B3}:host.dark .spinnerContainer .labelsContainer{color:var(--white)}:host.dark .spinnerContainer .labelsContainer.overlayed{color:var(--white)}:host.dark .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.dark .mat-progress-spinner.spinner ::ng-deep circle,:host.dark .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}"]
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
    var templateObject_1$i;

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
                            material.MatIconModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
        function DxcSwitchComponent(utils, themeService) {
            this.utils = utils;
            this.themeService = themeService;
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
            this.checkedChange = new core.EventEmitter();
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
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        };
        /**
         * @param {?} event
         * @return {?}
         */
        DxcSwitchComponent.prototype.onChange = /**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            this.checkedChange.emit(event.checked);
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
                return emotion.css(templateObject_1$j || (templateObject_1$j = __makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), this.sizes[size]);
            }
            return emotion.css(templateObject_2$e || (templateObject_2$e = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[size]);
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
                return emotion.css(templateObject_3$d || (templateObject_3$d = __makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
            }
        };
        /**
         * @return {?}
         */
        DxcSwitchComponent.prototype.setBarColor = /**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var color = this.themeService.getActiveTheme().properties["--darkGrey"] + "66";
            return emotion.css(templateObject_4$a || (templateObject_4$a = __makeTemplateObject(["\n      background-color: ", ";\n    "], ["\n      background-color: ", ";\n    "])), color);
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
            return emotion.css(templateObject_5$9 || (templateObject_5$9 = __makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          ", "\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "], ["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          ", "\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setBarColor(), this.setTextAlign(inputs.labelPosition));
        };
        DxcSwitchComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-switch",
                        template: "<mat-slide-toggle\r\n  theme\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChange($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                        providers: [CssUtils],
                        styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}"]
                    }] }
        ];
        /** @nocollapse */
        DxcSwitchComponent.ctorParameters = function () { return [
            { type: CssUtils },
            { type: ThemeService, decorators: [{ type: core.Inject, args: ['ThemeService',] }] }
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
            checkedChange: [{ type: core.Output }]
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
        DxcSwitchComponent.prototype.checkedChange;
        /** @type {?} */
        DxcSwitchComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcSwitchComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcSwitchComponent.prototype.utils;
        /**
         * @type {?}
         * @private
         */
        DxcSwitchComponent.prototype.themeService;
    }
    var templateObject_1$j, templateObject_2$e, templateObject_3$d, templateObject_4$a, templateObject_5$9;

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
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
            this.selectedIndex = 0;
            this.activeTabIndexChange = new core.EventEmitter();
            this.defaultInputs = new rxjs.BehaviorSubject({
                mode: "filled",
                theme: "light",
                disableRipple: false,
                margin: null
            });
        }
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
        DxcTabsComponent.prototype.activeTabIndexChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.activeTabIndexChange.emit($event);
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
            return emotion.css(templateObject_1$k || (templateObject_1$k = __makeTemplateObject(["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "], ["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin));
        };
        DxcTabsComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-tabs",
                        template: "<mat-tab-group\r\n  theme\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  (selectedIndexChange)=\"activeTabIndexChanged($event)\"\r\n  [disableRipple] =\"disableRipple\"\r\n  [(selectedIndex)] = \"selectedIndex\">\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                        providers: [CssUtils],
                        styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:-ms-inline-grid;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:-ms-grid;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey)}"]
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
            selectedIndex: [{ type: core.Input, args: ["activeTabIndex",] }],
            activeTabIndexChange: [{ type: core.Output }],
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
        /** @type {?} */
        DxcTabsComponent.prototype.selectedIndex;
        /** @type {?} */
        DxcTabsComponent.prototype.activeTabIndexChange;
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
    var templateObject_1$k;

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
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
                        ],
                        exports: [DxcTabsComponent, DxcTabComponent],
                        entryComponents: [material.MatTab, material.MatTabGroup]
                    },] }
        ];
        return DxcTabsModule;
    }());

    /**
     * @fileoverview added by tsickle
     * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
     * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
     */
    var DxcTextInputComponent = /** @class */ (function () {
        function DxcTextInputComponent(utils) {
            this.utils = utils;
            this.isLight = true;
            this.isDark = false;
            this.isDisabled = false;
            this.theme = "light";
            this.disabled = false;
            this.required = false;
            this.multiline = false;
            this.invalid = false;
            this.onClickSuffix = new core.EventEmitter();
            this.onClickPrefix = new core.EventEmitter();
            this.onChange = new core.EventEmitter();
            this.onBlur = new core.EventEmitter();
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
                multiline: false,
                invalid: false,
                label: null,
                assistiveText: null,
                name: null,
                value: null,
                margin: null,
                size: "medium"
            });
            this.formControl = new forms.FormControl();
            this.matcher = new InvalidStateMatcher$1();
        }
        /**
         * @return {?}
         */
        DxcTextInputComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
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
            // this.disabled ? this.formControl.disable() : this.formControl.enable();
            this.value = this.value || "";
            this.matcher.setInvalid(this.invalid);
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
        DxcTextInputComponent.prototype.onChanged = /**
         * @param {?} $event
         * @return {?}
         */
        function ($event) {
            this.value = $event.target.value;
            this.onChange.emit(this.value);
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
            this.onBlur.emit($event.target.value);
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
            this.onClickSuffix.emit();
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
            this.onClickPrefix.emit();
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
            return emotion.css(templateObject_1$l || (templateObject_1$l = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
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
            return emotion.css(templateObject_2$f || (templateObject_2$f = __makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.utils.calculateMinWidth(this.sizes, inputs.margin));
        };
        DxcTextInputComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-input-text",
                        template: "<mat-form-field theme [class.disabled]=\"disabled\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\"\r\n  >\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    [value]=\"value\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"'text'\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (input)=\"onChanged($event)\"\r\n  />\r\n  <textarea\r\n    *ngIf=\"multiline\"\r\n    matInput\r\n    [value]=\"value\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"'text'\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (input)=\"onChanged($event)\"\r\n  ></textarea>\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                        changeDetection: core.ChangeDetectionStrategy.OnPush,
                        providers: [CssUtils],
                        styles: [":host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}"]
                    }] }
        ];
        /** @nocollapse */
        DxcTextInputComponent.ctorParameters = function () { return [
            { type: CssUtils }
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
            theme: [{ type: core.Input }],
            disabled: [{ type: core.Input }],
            required: [{ type: core.Input }],
            multiline: [{ type: core.Input }],
            invalid: [{ type: core.Input }],
            label: [{ type: core.Input }],
            assistiveText: [{ type: core.Input }],
            name: [{ type: core.Input }],
            value: [{ type: core.Input }],
            margin: [{ type: core.Input }],
            size: [{ type: core.Input }],
            onClickSuffix: [{ type: core.Output }],
            onClickPrefix: [{ type: core.Output }],
            onChange: [{ type: core.Output }],
            onBlur: [{ type: core.Output }]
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
        DxcTextInputComponent.prototype.theme;
        /** @type {?} */
        DxcTextInputComponent.prototype.disabled;
        /** @type {?} */
        DxcTextInputComponent.prototype.required;
        /** @type {?} */
        DxcTextInputComponent.prototype.multiline;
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
        DxcTextInputComponent.prototype.margin;
        /** @type {?} */
        DxcTextInputComponent.prototype.size;
        /** @type {?} */
        DxcTextInputComponent.prototype.onClickSuffix;
        /** @type {?} */
        DxcTextInputComponent.prototype.onClickPrefix;
        /** @type {?} */
        DxcTextInputComponent.prototype.onChange;
        /** @type {?} */
        DxcTextInputComponent.prototype.onBlur;
        /** @type {?} */
        DxcTextInputComponent.prototype.sizes;
        /** @type {?} */
        DxcTextInputComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcTextInputComponent.prototype.formControl;
        /** @type {?} */
        DxcTextInputComponent.prototype.matcher;
        /**
         * @type {?}
         * @private
         */
        DxcTextInputComponent.prototype.utils;
    }
    /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    var /**
     * Error when invalid control is dirty, touched, or submitted.
     */
    InvalidStateMatcher$1 = /** @class */ (function () {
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
        InvalidStateMatcher$1.prototype.invalid;
    }
    var templateObject_1$l, templateObject_2$f;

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
                        declarations: [DxcTextInputComponent],
                        imports: [
                            common.CommonModule,
                            forms.ReactiveFormsModule,
                            material.MatInputModule,
                            material.MatFormFieldModule,
                            forms.FormsModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
                        ],
                        exports: [DxcTextInputComponent]
                    },] }
        ];
        return DXCInputTextModule;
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
        function () { };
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
            this.onClick.emit($event);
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
            return emotion.css(templateObject_2$g || (templateObject_2$g = __makeTemplateObject(["\n      padding: 12px 30px;\n    "], ["\n      padding: 12px 30px;\n    "])));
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
            return emotion.css(templateObject_3$e || (templateObject_3$e = __makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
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
            return emotion.css(templateObject_4$b || (templateObject_4$b = __makeTemplateObject(["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ", ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "], ["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ",
                ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.setPadding(inputs.size), this.setPadding(inputs.size), inputs.iconPosition === "after"
                ? "row-reverse"
                : "row");
        };
        DxcToggleComponent.decorators = [
            { type: core.Component, args: [{
                        selector: "dxc-toggle",
                        template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  checked=\"{{selected}}\"\r\n  (change)=\"onClickHandler($event)\"\r\n  disabled=\"{{disabled}}\"\r\n  disableRipple=\"{{disableRipple}}\"\r\n  theme\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                        providers: [CssUtils],
                        styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black);color:var(--yellow)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack);color:var(--yellow)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white);border-color:var(--white)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}"]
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
        DxcToggleComponent.prototype.defaultInputs;
        /** @type {?} */
        DxcToggleComponent.prototype.sizes;
        /**
         * @type {?}
         * @private
         */
        DxcToggleComponent.prototype.utils;
    }
    var templateObject_1$m, templateObject_2$g, templateObject_3$e, templateObject_4$b;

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
                            material.MatButtonToggleModule,
                            ThemeModule.forRoot({
                                themes: [defaultTheme],
                                active: "default"
                            })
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
                        template: "<dxc-transactions *ngIf=\"uploadedVisibility()\" [successfulCount]=\"getSuccessfullyUploadedFiles()\" [filesSummary]=\"uploadedFiles\"></dxc-transactions>\r\n<dxc-drag-and-drop *ngIf=\"toUploadVisibility()\" [summaryVisible]=\"uploadedVisibility()\" (onAddFile)=\"addFiles($event)\"></dxc-drag-and-drop>\r\n<dxc-files-to-upload *ngIf=\"!toUploadVisibility()\" [summaryVisible]=\"uploadedVisibility()\" [filesToUpload]=\"getFilesToUpload()\" (onAddFile)=\"addFiles($event)\" (upload)=\"handleUpload()\"></dxc-files-to-upload>",
                        styles: [":host{box-shadow:0 3px 6px #00000029;width:100%;border-radius:4px;height:400px;display:-webkit-box;display:flex}"]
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
                        template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                        styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey);margin-bottom:20px}"]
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
                        styles: [":host{display:block;width:inherit;height:calc(400px - 73px)}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}:host .previewContainer{overflow-y:auto;display:block;padding:20px;height:287px}"]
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
                        styles: [":host{padding:25px 60px 25px 40px;display:-webkit-box;display:flex;-webkit-box-pack:justify;justify-content:space-between;border-bottom:1px solid var(--lightGrey)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite)}:host:hover .removeIcon{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;cursor:pointer}:host .info{display:-webkit-box;display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:-webkit-box;display:flex;-webkit-box-pack:center;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-pack:justify;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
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
                        styles: [":host{display:block}:host .dragAndDropLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey)}:host .uploadButtons{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:end;justify-content:flex-end}"]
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
                        styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey)}:host .header .successCount span{font-weight:700}"]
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
                        styles: [":host{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed)}"]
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
            this.disableTabsRipple = false;
            this.stickAtPx = 0;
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
        }
        ;
        ;
        /**
         * @return {?}
         */
        DxcTabbedSectionComponent.prototype.ngOnInit = /**
         * @return {?}
         */
        function () {
            var _this = this;
            this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
            this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
            this.sectionTabGroup.activeTabIndexChange.subscribe((/**
             * @param {?} sectionId
             * @return {?}
             */
            function (sectionId) { return _this.selectecTab = sectionId; }));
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
                this.sectionTabGroup.selectedIndex = +sectionId;
            }
            else {
                this.sectionTabGroup.selectedIndex = 0;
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
            return emotion.css(templateObject_3$f || (templateObject_3$f = __makeTemplateObject(["\n     #dxcTabbedSection .mat-tab-group {\n        ", ";\n      }"], ["\n     #dxcTabbedSection .mat-tab-group {\n        ",
                ";\n      }"])), input.stickAtPx ? emotion.css(templateObject_1$n || (templateObject_1$n = __makeTemplateObject(["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"], ["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"])), +input.stickAtPx) : emotion.css(templateObject_2$h || (templateObject_2$h = __makeTemplateObject(["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "], ["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "]))));
        };
        DxcTabbedSectionComponent.decorators = [
            { type: core.Component, args: [{
                        selector: 'dxc-tabbed-section',
                        template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\">\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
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
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.disableTabsRipple;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.stickAtPx;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.sections;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.sectionTabGroup;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.tabChange;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.selectecTab;
        /** @type {?} */
        DxcTabbedSectionComponent.prototype.styledDxcSectionTabbedGroup;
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
    var templateObject_1$n, templateObject_2$h, templateObject_3$f;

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
                            platformBrowser.BrowserModule,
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
            this.currentPage = 1;
            this.firstFunction.emit(this.currentPage);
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
            this.currentPage = +this.currentPage + 1;
            this.nextFunction.emit(this.currentPage);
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
            this.currentPage = +this.currentPage - 1;
            this.prevFunction.emit(this.currentPage);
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
            this.currentPage = this.totalPages;
            this.lastFunction.emit(this.currentPage);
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
                        template: "<div class=\"paginator-container\">\r\n    <div class=\"labels-container\">\r\n        <span class=\"total-items-container\">\r\n            {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n        </span>\r\n        <dxc-button *ngIf=\"showFirst\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onFirstHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"firstImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showPrev\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onPrevHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"prevImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <span>\r\n                 Page: {{ currentPageInternal }} of {{ totalPages }}\r\n        </span>\r\n        <dxc-button *ngIf=\"showNext\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onNextHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"nextImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showLast\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onLastHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"lastImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n    </div>\r\n</div>",
                        styles: [".pagination{margin-top:20px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center}.paginator-container{display:-webkit-box;display:flex;height:64px;background-color:#d1d9e0!important}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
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
        /** @type {?} */
        DxcPaginatorComponent.prototype.currentPage;
        /** @type {?} */
        DxcPaginatorComponent.prototype.itemsPerPage;
        /** @type {?} */
        DxcPaginatorComponent.prototype.totalItems;
        /** @type {?} */
        DxcPaginatorComponent.prototype.paginationActions;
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

    exports.DXCAlertModule = DXCAlertModule;
    exports.DXCDialogModule = DXCDialogModule;
    exports.DXCDropdownModule = DXCDropdownModule;
    exports.DXCFooterModule = DXCFooterModule;
    exports.DXCHeaderModule = DXCHeaderModule;
    exports.DXCInputTextModule = DXCInputTextModule;
    exports.DXCSelectModule = DXCSelectModule;
    exports.DXCToggleModule = DXCToggleModule;
    exports.DXCUploadModule = DXCUploadModule;
    exports.DxcAccordionComponent = DxcAccordionComponent;
    exports.DxcAccordionModule = DxcAccordionModule;
    exports.DxcAlertComponent = DxcAlertComponent;
    exports.DxcBoxComponent = DxcBoxComponent;
    exports.DxcBoxModule = DxcBoxModule;
    exports.DxcButtonComponent = DxcButtonComponent;
    exports.DxcButtonModule = DxcButtonModule;
    exports.DxcCardComponent = DxcCardComponent;
    exports.DxcCardModule = DxcCardModule;
    exports.DxcCheckboxComponent = DxcCheckboxComponent;
    exports.DxcCheckboxModule = DxcCheckboxModule;
    exports.DxcDateComponent = DxcDateComponent;
    exports.DxcDateModule = DxcDateModule;
    exports.DxcDialogComponent = DxcDialogComponent;
    exports.DxcDropdownComponent = DxcDropdownComponent;
    exports.DxcFooterComponent = DxcFooterComponent;
    exports.DxcHeaderComponent = DxcHeaderComponent;
    exports.DxcPaginatorComponent = DxcPaginatorComponent;
    exports.DxcPaginatorModule = DxcPaginatorModule;
    exports.DxcProgressbarComponent = DxcProgressbarComponent;
    exports.DxcProgressbarModule = DxcProgressbarModule;
    exports.DxcRadioComponent = DxcRadioComponent;
    exports.DxcRadioModule = DxcRadioModule;
    exports.DxcSelectComponent = DxcSelectComponent;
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
    exports.Formats = Formats;
    exports.MY_FORMATS = MY_FORMATS;
    exports.ScrollSpyModule = ScrollSpyModule;
    exports.ThemeModule = ThemeModule;
    exports.ThemeService = ThemeService;
    exports.ɵa = ScrollSpyDirective;
    exports.ɵb = THEMES;
    exports.ɵc = ACTIVE_THEME;
    exports.ɵe = ThemeDirective;
    exports.ɵf = CssUtils;
    exports.ɵg = ThemeModule;
    exports.ɵh = defaultTheme;
    exports.ɵi = DXCMaskDirective;
    exports.ɵj = defaultTheme;
    exports.ɵk = DxcTabComponent;
    exports.ɵl = DxcDragAndDropComponent;
    exports.ɵm = DxcFilePreviewComponent;
    exports.ɵn = DxcFilesPreviewComponent;
    exports.ɵo = DxcUploadButtonsComponent;
    exports.ɵp = DxcFilesToUploadComponent;
    exports.ɵq = DxcTransactionsComponent;
    exports.ɵr = DxcTransactionComponent;

    Object.defineProperty(exports, '__esModule', { value: true });

})));
//# sourceMappingURL=diaas-dxc-ngx-cdk.umd.js.map
