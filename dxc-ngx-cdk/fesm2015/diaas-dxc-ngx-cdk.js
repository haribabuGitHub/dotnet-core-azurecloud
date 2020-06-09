import { EventEmitter, Directive, ElementRef, Input, Output, NgModule, InjectionToken, Injectable, Inject, Component, HostBinding, ViewChild, ChangeDetectionStrategy, HostListener, ChangeDetectorRef, QueryList, ContentChildren } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { Subject, BehaviorSubject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { css } from 'emotion';
import { MatExpansionModule, MatIconModule, MatSnackBarModule, MatButtonModule, MatCardModule, MatCheckboxModule, MatDatepickerModule, MatNativeDateModule, MatInputModule, MatFormFieldModule, DateAdapter, MAT_DATE_LOCALE, MAT_DATE_FORMATS, MatMenuModule, MatToolbarModule, MatProgressBarModule, MatRadioModule, MatSelectModule, MatSliderModule, MatProgressSpinnerModule, MatSlideToggleModule, MatTab, MatTabGroup, MatTabsModule, MatButtonToggleModule, MatTooltipModule } from '@angular/material';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, FormControl, ReactiveFormsModule } from '@angular/forms';
import * as momentImported from 'moment';
import { NgxMaskModule } from 'ngx-mask';
import { maskInput } from 'vanilla-text-mask/dist/vanillaTextMask.js';
import { MatMomentDateModule, MomentDateAdapter } from '@angular/material-moment-adapter';
import { BrowserModule } from '@angular/platform-browser';
import { isArray } from 'util';
import { EventEmitter as EventEmitter$1 } from 'events';

/**
 * @fileoverview added by tsickle
 * Generated from: lib/scroll-spy/scroll-spy.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
;
class ScrollSpyDirective {
    /**
     * @param {?} _el
     */
    constructor(_el) {
        this._el = _el;
        this.spiedTags = [];
        this.offset = 0;
        this.sectionChange = new EventEmitter();
    }
    ;
    /**
     * @param {?} event
     * @return {?}
     */
    track(event) {
        /** @type {?} */
        let currentSection;
        /** @type {?} */
        const children = this._el.nativeElement.children;
        /** @type {?} */
        const scrollTop = event.target.scrollingElement.scrollTop;
        /** @type {?} */
        const parentOffset = event.target.scrollingElement.offsetTop + this.offset;
        for (let i = 0; i < children.length; i++) {
            /** @type {?} */
            const element = children[i];
            if (this.spiedTags.some((/**
             * @param {?} spiedTag
             * @return {?}
             */
            spiedTag => spiedTag === element.tagName))) {
                if ((element.offsetTop - parentOffset - 5) <= scrollTop) {
                    currentSection = element.id;
                }
            }
        }
        if (currentSection !== this.currentSection && currentSection !== undefined) {
            this.currentSection = currentSection.substr(currentSection.length - 1);
            this.sectionChange.emit(this.currentSection);
        }
    }
}
ScrollSpyDirective.decorators = [
    { type: Directive, args: [{
                selector: '[scroll-spy]',
                host: { '(window:scroll)': 'track($event)' }
            },] }
];
/** @nocollapse */
ScrollSpyDirective.ctorParameters = () => [
    { type: ElementRef }
];
ScrollSpyDirective.propDecorators = {
    spiedTags: [{ type: Input }],
    offset: [{ type: Input }],
    sectionChange: [{ type: Output }]
};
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
class ScrollSpyModule {
}
ScrollSpyModule.decorators = [
    { type: NgModule, args: [{
                declarations: [ScrollSpyDirective],
                exports: [ScrollSpyDirective]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/symbols.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const THEMES = new InjectionToken('THEMES');
/** @type {?} */
const ACTIVE_THEME = new InjectionToken('ACTIVE_THEME');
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
class ThemeService {
    /**
     * @param {?} themes
     * @param {?} theme
     */
    constructor(themes, theme) {
        this.themes = themes;
        this.theme = theme;
        this.themeChange = new EventEmitter();
    }
    /**
     * @param {?} name
     * @return {?}
     */
    getTheme(name) {
        /** @type {?} */
        const theme = this.themes.find((/**
         * @param {?} t
         * @return {?}
         */
        t => t.name === name));
        if (!theme) {
            throw new Error(`Theme not found: '${name}'`);
        }
        return theme;
    }
    /**
     * @return {?}
     */
    getActiveTheme() {
        return this.getTheme(this.theme);
    }
    /**
     * @param {?} propName
     * @return {?}
     */
    getProperty(propName) {
        return this.getActiveTheme().properties[propName];
    }
    /**
     * @param {?} name
     * @return {?}
     */
    setTheme(name) {
        this.theme = name;
        this.themeChange.emit(this.getActiveTheme());
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    registerTheme(theme) {
        this.themes.push(theme);
    }
    /**
     * @param {?} name
     * @param {?} properties
     * @return {?}
     */
    updateTheme(name, properties) {
        /** @type {?} */
        const theme = this.getTheme(name);
        theme.properties = Object.assign({}, theme.properties, properties);
        if (name === this.theme) {
            this.themeChange.emit(theme);
        }
    }
}
ThemeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ThemeService.ctorParameters = () => [
    { type: Array, decorators: [{ type: Inject, args: [THEMES,] }] },
    { type: String, decorators: [{ type: Inject, args: [ACTIVE_THEME,] }] }
];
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
class ThemeDirective {
    /**
     * @param {?} _elementRef
     * @param {?} _themeService
     */
    constructor(_elementRef, _themeService) {
        this._elementRef = _elementRef;
        this._themeService = _themeService;
        this._destroy$ = new Subject();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        /** @type {?} */
        const active = this._themeService.getActiveTheme();
        if (active) {
            this.updateTheme(active);
        }
        this._themeService.themeChange
            .pipe(takeUntil(this._destroy$))
            .subscribe((/**
         * @param {?} theme
         * @return {?}
         */
        (theme) => {
            this.updateTheme(theme);
        }));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this._destroy$.next();
        this._destroy$.complete();
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    updateTheme(theme) {
        for (const key in theme.properties) {
            this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
        }
        // remove old theme
        for (const name of this._themeService.theme) {
            this._elementRef.nativeElement.classList.remove(`${name}-theme`);
        }
        // alias element with theme name
        this._elementRef.nativeElement.classList.add(`${theme.name}-theme`);
    }
}
ThemeDirective.decorators = [
    { type: Directive, args: [{
                selector: '[theme]'
            },] }
];
/** @nocollapse */
ThemeDirective.ctorParameters = () => [
    { type: ElementRef },
    { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
];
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
class ThemeModule {
    /**
     * @param {?} options
     * @return {?}
     */
    static forRoot(options) {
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
    }
}
ThemeModule.decorators = [
    { type: NgModule, args: [{
                imports: [CommonModule],
                providers: [ThemeService],
                declarations: [ThemeDirective],
                exports: [ThemeDirective]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/variables.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const colors = {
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
const spaces = {
    xxsmall: "6px",
    xsmall: "16px",
    small: "24px",
    medium: "36px",
    large: "48px",
    xlarge: "64px",
    xxlarge: "100px"
};
/** @type {?} */
const responsiveSizes = {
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
class CssUtils {
    /**
     * @param {?} margin
     * @return {?}
     */
    getMargins(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-left: ${spaces[margin["left"]]};
          margin-top: ${spaces[margin["top"]]};
          margin-right: ${spaces[margin["right"]]};
          margin-bottom: ${spaces[margin["bottom"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    getTopMargin(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin-top: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-top: ${spaces[margin["top"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} padding
     * @return {?}
     */
    getPaddings(padding) {
        return padding && typeof padding !== "object"
            ? css `
          padding: ${spaces[padding]};
        `
            : padding && padding !== null
                ? css `
          padding-left: ${spaces[padding["left"]]};
          padding-top: ${spaces[padding["top"]]};
          padding-right: ${spaces[padding["right"]]};
          padding-bottom: ${spaces[padding["bottom"]]};
        `
                : css `
          padding: 0px;
        `;
    }
    /**
     * @param {?} sizes
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(sizes, inputs) {
        /** @type {?} */
        const width = sizes[inputs.size];
        /** @type {?} */
        let margins = "";
        if (inputs.size === "fillParent" && inputs.margin) {
            margins = this.getPaddingOrMargin(sizes, inputs.margin);
        }
        /** @type {?} */
        let paddings = "";
        if (inputs.padding) {
            paddings = this.getPaddingOrMargin(sizes, inputs.padding);
        }
        if (paddings || margins) {
            return css `
        width: calc(${width} ${paddings} ${margins});
      `;
        }
        else {
            return css `
        width: ${width};
      `;
        }
    }
    /**
     * @param {?} size
     * @param {?} paddingOrMargin
     * @return {?}
     */
    getPaddingOrMargin(size, paddingOrMargin) {
        /** @type {?} */
        let finalPaddingOrMargin = "";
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
    }
    /**
     * @param {?} size
     * @param {?} padding
     * @return {?}
     */
    calculateWidthWithSize(size, padding) {
        /** @type {?} */
        let paddings = "";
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
        return css `
      width: calc(${size} ${paddings});
    `;
    }
    /**
     * @param {?} sizes
     * @param {?} margin
     * @return {?}
     */
    calculateMinWidth(sizes, margin) {
        /** @type {?} */
        const value = margin && typeof margin !== "object"
            ? css `
            min-width: calc(
              ${sizes["small"]} - ${spaces[margin]} - ${spaces[margin]}
            );
          `
            : margin
                ? margin["right"] === undefined && margin["left"]
                    ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["left"]]});
            `
                    : margin["left"] === undefined && margin["right"]
                        ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["right"]]});
            `
                        : margin["left"] && margin["right"]
                            ? css `
              min-width: calc(
                ${sizes["small"]} - ${spaces[margin["left"]]} -${spaces[margin["right"]]}
              );
            `
                            : css `
              min-width: ${sizes["small"]};
            `
                : css `
            min-width: ${sizes["small"]};
          `;
        return value;
    }
    /**
     * @param {?} shadowDepth
     * @return {?}
     */
    getBoxShadow(shadowDepth) {
        switch (shadowDepth) {
            case "1":
                return css `
          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),
            0px 1px 1px 0px rgba(0, 0, 0, 0.14),
            0px 1px 3px 0px rgba(0, 0, 0, 0.12);
        `;
            case "2":
                return css `
          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),
            0px 3px 4px 0px rgba(0, 0, 0, 0.14),
            0px 1px 8px 0px rgba(0, 0, 0, 0.12);
        `;
            default:
                return css `
          box-shadow: none;
        `;
        }
    }
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-accordion/dxc-accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcAccordionComponent {
    /**
     * @param {?} cssUtils
     */
    constructor(cssUtils) {
        this.cssUtils = cssUtils;
        this.disabled = false;
        this.isExpanded = false;
        this.onClick = new EventEmitter();
        this.opened = false;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            margin: null,
            padding: null,
            disabled: false
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        if (!this.disabled) {
            this.opened = !this.opened;
            this.onClick.emit(this.opened);
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      cursor: ${inputs.disabled ? "not-allowed" : "pointer"};
      ${this.cssUtils.getMargins(inputs.margin)}
      div.mat-expansion-panel-content {
          div.mat-expansion-panel-body {
            display: flex;
            cursor: default;
            ${this.cssUtils.getPaddings(inputs.padding)}
      }
    }
    `;
    }
}
DxcAccordionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-accordion',
                template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"isExpanded\">\r\n    <mat-expansion-panel-header (click) = \"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{-webkit-box-align:center;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-pack:end;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;-webkit-box-pack:end;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black);border:2px solid var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black);border:2px solid var(--lightGrey);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white);opacity:.5}"]
            }] }
];
/** @nocollapse */
DxcAccordionComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcAccordionComponent.propDecorators = {
    mode: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    assistiveText: [{ type: Input }],
    disabled: [{ type: Input }],
    isExpanded: [{ type: Input }],
    onClick: [{ type: Output }],
    theme: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ['class.light',] }],
    isDark: [{ type: HostBinding, args: ['class.dark',] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-accordion/dxc-accordion.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcAccordionModule {
}
DxcAccordionModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcAccordionComponent],
                imports: [CommonModule, MatExpansionModule, MatIconModule, BrowserAnimationsModule],
                exports: [DxcAccordionComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-alert/dxc-alert.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcAlertComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.type = "info";
        this.mode = "inline";
        this.onClose = new EventEmitter();
        this.isCloseVisible = false;
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fitContent: "unset"
        };
        this.defaultInputs = new BehaviorSubject({
            mode: "inline",
            margin: null,
            type: "info",
            size: "fitContent"
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isCloseVisible = this.onClose.observers.length > 0;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .container {
      font-size: 12px;
      overflow: hidden;
      box-shadow: 0px 3px 6px #00000012;
      border-radius: 4px;
      font-family: "Open Sans", sans-serif;
      z-index: 300;
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.calculateWidth(this.sizes, inputs)}
      cursor: default;
      ${inputs.mode && inputs.mode === "modal"
            ? css `
              justify-content: center;
              align-items: center;
            `
            : css ``}
      ${this.setBackgroundColorByAlertType(inputs.type)}
      }

    `;
    }
    /**
     * @param {?} type
     * @return {?}
     */
    setBackgroundColorByAlertType(type) {
        switch (type) {
            case "info":
                return css `
          background-color: ${colors.lightBlue};
        `;
            case "confirm":
                return css `
          background-color: ${colors.lightGreen};
        `;
            case "warning":
                return css `
          background-color: ${colors.lightYellow};
        `;
            case "error":
                return css `
          background-color: ${colors.lightPink};
        `;
            default:
                return css `
          background-color: ${colors.lightPink};
        `;
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onCloseHandler($event) {
        this.onClose.emit($event);
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("content");
            // this.content.nativeElement.parentElement.setAttribute('style','min-width: 348px; max-width: 590px;min-height: 92px;');
        }
        else {
            // this.content.nativeElement.parentElement.setAttribute('style','min-width: 590px;max-width: 810px;min-height: 48px;');
        }
    }
}
DxcAlertComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-alert",
                template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\" theme>\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host .alert{display:-webkit-box;display:flex}:host .alert.modal{width:100%;height:100%;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);-webkit-transition:box-shadow .3s cubic-bezier(.4,0,.2,1);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:-webkit-box;display:flex;-webkit-box-flex:1;flex-grow:1;overflow:hidden;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:-webkit-inline-box;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0}:host .container .alertHeader .closeIcon{display:-webkit-box;display:flex;-webkit-box-pack:end;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue)}:host .warningHeader{background-color:var(--lightYellow)}:host .errorHeader{background-color:var(--lightPink)}:host .confirmHeader{background-color:var(--lightGreen)}"]
            }] }
];
/** @nocollapse */
DxcAlertComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcAlertComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    type: [{ type: Input }],
    mode: [{ type: Input }],
    inlineText: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onClose: [{ type: Output }],
    content: [{ type: ViewChild, args: ["contents", { static: true },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/defaultTheme.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const defaultTheme = {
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
class DXCAlertModule {
}
DXCAlertModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcAlertComponent],
                imports: [CommonModule, MatSnackBarModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })],
                exports: [DxcAlertComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-box/dxc-box.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcBoxComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.sizes = {
            small: "60px",
            smallplus: "120px",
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
    calculateWidth(inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css `width:unset`;
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: ${inputs.display};
      border-radius: 4px;
      overflow: hidden;

      ${this.utils.getBoxShadow(inputs.shadowDepth)}
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.getPaddings(inputs.padding)}
      ${this.calculateWidth(inputs)}
    `;
    }
}
DxcBoxComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-box',
                template: "<ng-content></ng-content>\r\n",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcBoxComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcBoxComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    shadowDepth: [{ type: Input }],
    display: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    size: [{ type: Input }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-box/dxc-box.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcBoxModule {
}
DxcBoxModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcBoxComponent],
                imports: [CommonModule],
                exports: [DxcBoxComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-button/dxc-button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcButtonComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} size
     * @return {?}
     */
    setPadding(size) {
        if (size === "small") {
            return css `
        padding: 11px;
        min-width: calc(100% - 22px);
      `;
        }
        return css `
      padding: 12px 30px;
      min-width: unset;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      vertical-align: middle;
      ${this.utils.calculateWidth(this.sizes, inputs)}
      button.mat-raised-button,
      button.mat-button,
      button.mat-stroked-button,
      button.mat-flat-button {
        ${this.setPadding(inputs.size)}
        border-radius: 4px;
        width: 100%;
        min-height: 43px;
        line-height: 19px;
        font-size: 14px;
        font-weight: 500;
        white-space: normal;
        letter-spacing: 1px;
        img {
          height: 15px;
          width: 15px;
          z-index: 20;
        }
        .mat-ripple-element {
          transition-duration: 200ms !important;
          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
        }
        span.mat-button-wrapper {
          text-transform: uppercase;
          display: flex;
          align-items: center;
          justify-content: center;

          & > span {
            display: block;
            width: 100%;
            z-index: 20;
            white-space: normal;
            overflow: hidden;
            text-overflow: ellipsis;
            text-align: center;
          }
          .icon-before {
            margin-right: 10px;
          }
          .icon-after {
            margin-left: 10px;
          }

          mat-icon {
            font-size: 20px;
            width: auto;
            height: auto;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          i {
            font-size: 18px;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          mat-icon:first-child,
          i:first-child {
            margin-right: 6px;

            &:last-child {
              margin-right: 6px;
              margin-left: 6px;
            }
          }

          span + mat-icon,
          span + i {
            margin-left: 6px;
          }
        }

        &:attr(disabled) {
          cursor: not-allowed;
        }

        &:disabled {
          cursor: not-allowed;
          opacity: 0.5;
        }
      }

      button.mat-stroked-button {
        padding: 10px 28px;
      }
    `;
    }
}
DxcButtonComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-button",
                template: "<button\r\n  theme\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button\r\n  theme\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                providers: [CssUtils],
                styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow);color:var(--black)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black);color:var(--yellow)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow);color:var(--black)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black);color:var(--yellow)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack);color:var(--yellow)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white);background:0 0;border-color:var(--white);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white)}"]
            }] }
];
/** @nocollapse */
DxcButtonComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcButtonComponent.propDecorators = {
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    disableRipple: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-button/dxc-button.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcButtonModule {
}
DxcButtonModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcButtonComponent],
                imports: [
                    CommonModule,
                    MatButtonModule,
                    MatIconModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcButtonComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-card/dxc-card.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcCardComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
    ngOnChanges(changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngAfterContentChecked() {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("childComponents");
            this.content.nativeElement.parentElement.classList.add("hasChildren");
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} theme
     * @param {?} href
     * @param {?} outlined
     * @return {?}
     */
    applyTheme(theme, href, outlined) {
        if (theme === "dark") {
            return css `
        mat-card {
          background-color: var(--black);
          color: white;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid white 2px;
          color: white;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
        else if (theme === "medium") {
            return css `
        mat-card {
          background-color: var(--lightBlack);
          color: white;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid white 2px;
          color: white;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
        else {
            return css `
        mat-card {
          background-color: var(--white);
          color: black;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid black 2px;
          color: black;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getCursor(href) {
        if (this.onClick.observers.length > 0 || href) {
            return css `
        cursor: pointer;
      `;
        }
        else {
            return css ``;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getBorderOnHover(href) {
        if (this.onClick.observers.length > 0 || href) {
            return css `
        border-color: var(--yellow);
      `;
        }
        else {
            return css ``;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getShadowDepthOnHover(href) {
        if (this.onClick.observers.length > 0 || href) {
            return "2";
        }
        else {
            return "1";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      mat-card {
        ${this.utils.getMargins(inputs.margin)}
        ${this.getCursor(inputs.linkHref)}
        font-size: 14px;
        display: inline-flex;
        width: 400px;
        height: 220px;
        padding: 0px;
        .content {
          overflow: hidden;
          width: 260px;
        }
        img {
          height: 100%;
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${inputs.imageCover ? css `object-fit: cover` : css `object-fit: contain`};
        }

        .imageContainer {
          display: inline-flex;
          background-color: ${inputs.imageBgColor};
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${this.utils.getPaddings(inputs.imagePadding)}
        }
      }

      mat-card.after {
        flex-direction: row-reverse;
        align-items: stretch;
      }

      mat-card.before {
        flex-direction: row;
        align-items: stretch;
      }

      mat-card.above {
        flex-direction: column;
        align-items: center;
      }

      mat-card.below {
        flex-direction: column-reverse;
        align-items: center;
      }

      mat-card.before {
        .imageContainer {
          img {
            border-top-left-radius: 4px;
            border-bottom-left-radius: 4px;
          }
          border-top-left-radius: 4px;
          border-bottom-left-radius: 4px;
        }
      }

      mat-card.after {
        .imageContainer {
          img {
            border-top-right-radius: 4px;
            border-bottom-right-radius: 4px;
          }
          border-top-right-radius: 4px;
          border-bottom-right-radius: 4px;
        }
      }

      ${this.applyTheme(inputs.theme, inputs.linkHref, inputs.outlined)}
    `;
    }
}
DxcCardComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-card",
                template: "<mat-card\r\n  (click)=\"onClickHandler($event)\"\r\n  [ngClass]=\"[\r\n    outlined ? 'outlined' : '',\r\n    imagePosition === 'before'\r\n      ? 'before'\r\n      : imagePosition === 'after'\r\n      ? 'after'\r\n      : 'before'\r\n  ]\"\r\n>\r\n  <div class=\"imageContainer\">\r\n    <img *ngIf=\"imageSrc\" src=\"{{ imageSrc }}\" />\r\n  </div>\r\n  <div class=\"content\" #content>\r\n    <ng-content></ng-content>\r\n  </div>\r\n</mat-card>\r\n",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcCardComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcCardComponent.propDecorators = {
    imageSrc: [{ type: Input }],
    imagePosition: [{ type: Input }],
    imagePadding: [{ type: Input }],
    imageCover: [{ type: Input }],
    imageBgColor: [{ type: Input }],
    outlined: [{ type: Input }],
    theme: [{ type: Input }],
    margin: [{ type: Input }],
    linkHref: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    content: [{ type: ViewChild, args: ["content", { static: false },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-card/dxc-card.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcCardModule {
}
DxcCardModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcCardComponent],
                imports: [CommonModule, MatCardModule],
                exports: [DxcCardComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-checkbox/dxc-checkbox.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcCheckboxComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
        this.checkedChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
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
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onValueChange(event) {
        this.checkedChange.emit(event.checked);
    }
    /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    calculateWidth(margin, size) {
        if (size === "fillParent") {
            return css `
        width: ${this.sizes[size]};
      `;
        }
        return css `
      width: ${this.sizes[size]};
    `;
    }
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    setTextAlign(labelPosition) {
        if (labelPosition === "before") {
            return css `
        text-align: end;
      `;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.calculateWidth(inputs.margin, inputs.size)}
      display: inline-flex;
      mat-checkbox {
        width: 100%;
        label.mat-checkbox-layout {
          display: inline-flex;
          align-items: center;
          width: 100%;
          white-space: normal;

          span.mat-checkbox-label {
            width: calc(100% - 50px);
            word-break: break-word;
            ${this.setTextAlign(inputs.labelPosition)}
          }

          .mat-checkbox-inner-container {
            margin: 10px 15px;
            width: 20px;
            height: 20px;

            .mat-checkbox-background,
            .mat-checkbox-frame {
              border-radius: 4px;
            }

            .mat-checkbox-background {
              svg path {
                stroke: black !important;
                stroke-width: 3px;
              }
            }
          }
        }

        &.mat-checkbox-disabled {
          cursor: not-allowed;
        }

        .mat-checkbox-ripple {
          left: calc(50% - 23.3px);
          top: calc(50% - 23.3px);
          height: 46.6px;
          width: 46.6px;
        }

        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {
          height: 46.6px !important;
          width: 46.6px !important;
          left: 0px !important;
          top: 0px !important;
          opacity: 0.25;
        }

        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {
          opacity: 0.15;
        }
      }
    `;
    }
}
DxcCheckboxComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-checkbox",
                template: "<mat-checkbox\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onValueChange($event)\"\r\n  theme\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                providers: [CssUtils],
                styles: ["", ":host.light{display:-webkit-inline-box;display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:-webkit-inline-box;display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey)!important}"]
            }] }
];
/** @nocollapse */
DxcCheckboxComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcCheckboxComponent.propDecorators = {
    value: [{ type: Input }],
    theme: [{ type: Input }],
    checked: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    id: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    checkedChange: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-checkbox/dxc-checkbox.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcCheckboxModule {
}
DxcCheckboxModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcCheckboxComponent],
                imports: [
                    CommonModule,
                    MatCheckboxModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcCheckboxComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/** @type {?} */
const moment = momentImported;
/** @enum {number} */
const Formats = {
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
class DxcDateComponent {
    /**
     * @param {?} utils
     * @param {?} datePipe
     */
    constructor(utils, datePipe) {
        this.utils = utils;
        this.datePipe = datePipe;
        this.onChange = new EventEmitter();
        this.onInputChange = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.defaultInputs = new BehaviorSubject({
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
        this.formControl = new FormControl();
        this.sizes = {
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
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
        () => {
            this.picker._datepickerInput["_dateFormats"].display.dateInput = this.format.toUpperCase();
        }));
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let _dateValue = moment($event, this.format, true);
        if (_dateValue.isValid()) {
            this.value = $event;
            this.showValue = this.datePipe.transform(this.value, this.dateFormat());
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
        else {
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    dateInput($event) {
        this.onInputChange.emit($event.targetElement.value);
    }
    /**
     * @return {?}
     */
    dateFormat() {
        return this.format.toLowerCase().replace(/m/g, "M");
    }
    /**
     * Check the user format and throw an error if it is not compatible
     * @private
     * @return {?}
     */
    checkFormat() {
        /** @type {?} */
        const isFormatCorrect = Object.values(Formats).includes(this.format);
        if (!isFormatCorrect) {
            throw new Error("Invalid Date format");
        }
    }
    /**
     * @private
     * @return {?}
     */
    getTransformedValue() {
        /** @type {?} */
        const value = this.datePipe.transform(this.value, this.dateFormat());
        return value !== undefined && value !== null ?
            new Date(value) : undefined;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      &.disabled {
        cursor: not-allowed;
      }
      .disabled {
        cursor: not-allowed;
      }
      .mat-icon-button {
        width: 33px;
        height: 33px;
        .mat-button-ripple {
          width: 33px;
          height: 33px;
        }
      }
      .mat-form-field-suffix {
        margin-right: 8px;
      }

      .mat-form-field {
        ${this.utils.getMargins(inputs.margin)}
        ${this.utils.calculateWidth(this.sizes, inputs)}
        line-height: unset;
        &.form-field-should-float {
          label {
            color: black;
          }
        }
      }

      img {
        width: 20px;
        height: 20px;
      }

      .mat-form-field-wrapper {
      }
      .mat-datepicker-toggle-default-icon {
        width: 20px !important;
        height: 20px;
      }
      .mat-form-field-infix {
      }
      .mat-form-field-infix .mat-form-field-label-wrapper {
        display: flex;
        .mat-form-field-label {
          flex-direction: row-reverse;
          justify-content: flex-end;
          display: flex !important;
        }
      }

      .dxc-date-date-panel {
        padding: 20px;
        height: 314px;
        width: 256px;

        .mat-calendar-content {
          height: 88%;
        }
        .mat-calendar-table {
          height: 100%;
        }
        .mat-calendar-header {
          color: black;
          padding: 0px;
          .mat-calendar-controls {
            margin: 0px;
          }
          .mat-calendar-arrow {
            margin-left: 8px;
          }
        }
        div.mat-calendar-body-selected {
          border-color: var(--black);
          background: var(--black);
          color: var(--yellow);
        }
        mat-month-view .mat-calendar-body-cell-content {
          width: 28px;
          height: 28px;
        }
        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {
          &:hover {
            background-color: var(--lightGrey) !important;
          }
          mat-multi-year-view .mat-calendar-body-cell-content,
          mat-year-view .mat-calendar-body-cell-content {
            width: 55px;
            height: 33px;
          }
          .mat-calendar-period-button {
            padding: 0px;
            height: 34px;
            width: 94px;
            &:hover {
              background: #00000012;
            }
          }
        }
      }
    `;
    }
}
DxcDateComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-date",
                template: " <mat-form-field theme [class.disabled]=\"disabled\"> \r\n  <mat-label *ngIf=\"label && (showValue === null  || showValue === undefined)\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    [min]=\"min\"\r\n    [max]=\"max\"\r\n    [matDatepicker]=\"picker\"\r\n    [required]=\"required\"\r\n    [dxcMask]=\"maskObject\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (dateInput)=\"dateInput($event)\"\r\n    (dateChange)=\"valueChanged($event)\"\r\n    placeholder={{format}}\r\n    [(ngModel)] = \"showValue\"\r\n    (change)=\"valueChanged($event)\"\r\n  /> \r\n  <mat-datepicker-toggle matSuffix [for]=\"picker\">\r\n    <img *ngIf=\"iconSrc\" matDatepickerToggleIcon src=\"{{ iconSrc }}\" />\r\n  </mat-datepicker-toggle>\r\n  <mat-datepicker [panelClass]=\"'dxc-date-date-panel'\" #picker></mat-datepicker>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, DatePipe],
                styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white);color:var(--white)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::placeholder{color:var(--lightGrey)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}"]
            }] }
];
/** @nocollapse */
DxcDateComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: DatePipe }
];
DxcDateComponent.propDecorators = {
    min: [{ type: Input }],
    max: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    invalid: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    assistiveText: [{ type: Input }],
    iconSrc: [{ type: Input }],
    name: [{ type: Input }],
    id: [{ type: Input }],
    format: [{ type: Input }],
    showMask: [{ type: Input }],
    label: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onChange: [{ type: Output }],
    onInputChange: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    picker: [{ type: ViewChild, args: ["picker", { static: true },] }]
};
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
class InvalidStateMatcher {
    constructor() {
        this.invalid = false;
    }
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-mask.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCMaskDirective {
    /**
     * @param {?} element
     */
    constructor(element) {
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
    ngOnInit() {
        this.createRegExFromFormat();
        this.maskedInputController = maskInput(Object.assign({ inputElement: this.element.nativeElement }, this.maskConfig));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.maskedInputController.destroy();
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        if (this.maskedInputController && this.element.nativeElement.value) {
            this.maskedInputController.textMaskInputElement.update(this.element.nativeElement.value);
        }
    }
    /**
     * @private
     * @return {?}
     */
    createRegExFromFormat() {
        this.maskConfig.showMask = this.dxcMask.showMask || false;
        for (let i = 0; i < this.dxcMask.format.length; i++) {
            if (this.dxcMask.format[i].toUpperCase() === this.dxcMask.format[i].toLowerCase()) {
                this.maskConfig.mask.push(this.dxcMask.format[i]);
            }
            else {
                this.maskConfig.mask.push(new RegExp("\\d"));
            }
        }
    }
}
DXCMaskDirective.decorators = [
    { type: Directive, args: [{
                selector: `[dxcMask]`
            },] }
];
/** @nocollapse */
DXCMaskDirective.ctorParameters = () => [
    { type: ElementRef }
];
DXCMaskDirective.propDecorators = {
    dxcMask: [{ type: Input }]
};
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
const MY_FORMATS = {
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
class DxcDateModule {
}
DxcDateModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcDateComponent, DXCMaskDirective],
                imports: [
                    CommonModule,
                    MatDatepickerModule,
                    MatNativeDateModule,
                    MatInputModule,
                    MatNativeDateModule,
                    MatMomentDateModule,
                    MatFormFieldModule,
                    ReactiveFormsModule,
                    FormsModule,
                    NgxMaskModule.forRoot(),
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                providers: [
                    { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
                    { provide: MAT_DATE_FORMATS, useValue: MY_FORMATS },
                    DatePipe
                ],
                exports: [DxcDateComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dialog/dxc-dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcDialogComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            overlay: true,
            isCloseVisible: true,
            padding: null
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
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
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .dialog {
        position: fixed;
        z-index: 3300;
        right: 0px;
        bottom: 0px;
        top: 0px;
        left: 0px;
        .backOverlay {
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          position: fixed;
          opacity: 1;
          ${inputs.overlay
            ? css `
                background-color: rgba(0, 0, 0, 0.7);
              `
            : css `
                background-color: transparent;
              `}
          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
        }
        .container {
          display: flex;
          align-items: center;
          justify-content: center;
          height: 100%;
          outline: none;
          opacity: 1;
          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
          .dialogContainer {
            overflow: unset;
            max-width: 80%;
            min-width: 800px;
            ${inputs.isCloseVisible ? css `min-height: 72px;` : css ``}
            box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
            ${this.utils.getPaddings(inputs.padding)}
            display: flex;
            max-height: calc(100% - 96px);
            flex-direction: column;
            margin: 48px;
            position: relative;
            overflow-y: auto;
            border-radius: 4px;
            color: rgba(0, 0, 0, 0.87);
            transition: box-shadow 300ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
            background-color: var(--white);
            .closeIcon {
              display: flex;
              justify-content: flex-end;
              position: absolute;
              top: 20px;
              right: 20px;
              svg {
                cursor: pointer;
                width: 34px;
                height: 34px;
              }
            }
            .content {
              overflow-y: auto;
              &::-webkit-scrollbar {
                width: 3px;
              }
              &::-webkit-scrollbar-track {
                background-color: var(--lightGrey);
                border-radius: 3px;
              }
              &::-webkit-scrollbar-thumb {
                background-color: var(--darkGrey);
                border-radius: 3px;
              }
              ::-webkit-scrollbar {
                width: 3px;
              }
              ::-webkit-scrollbar-track {
                background-color: var(--lightGrey);
                border-radius: 3px;
              }
              ::-webkit-scrollbar-thumb {
                background-color: var(--darkGrey);
                border-radius: 3px;
              }
            }
          }
        }
      }
    `;
    }
}
DxcDialogComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-dialog",
                template: "<div theme class=\"dialog\">\r\n  <div class=\"backOverlay\" (click) = \"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\"></div>\r\n  <div class=\"container\">\r\n    <div class=\"dialogContainer\">\r\n      <span class=\"closeIcon\" *ngIf=\"isCloseVisible\" (click) = \"onCloseHandler($event)\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n          />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n      <div class=\"content\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcDialogComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcDialogComponent.propDecorators = {
    overlay: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    padding: [{ type: Input }],
    onCloseClick: [{ type: Output }],
    onBackgroundClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dialog/dxc-dialog.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCDialogModule {
}
DXCDialogModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcDialogComponent],
                imports: [
                    CommonModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcDialogComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dropdown/dxc-dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcDropdownComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
        this.selectOption = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            this.menuOptions = `${this.setDxcMenuOptionsStyle(this.defaultInputs.getValue())}`;
            this.menuOptions = `${this.setWidth()}`;
        }
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    getStylesForTheme(theme) {
        if (theme === "light") {
            return this.getStylesForLightTheme();
        }
        else {
            return this.getStylesForDarkTheme();
        }
    }
    /**
     * @param {?} theme
     * @param {?} mode
     * @return {?}
     */
    getBackgroundColorBaseOnModeAndTheme(theme, mode) {
        /** @type {?} */
        let backgroundColor = "";
        /** @type {?} */
        let borderColor = "";
        /** @type {?} */
        let color = "";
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
        return css `
      background-color: ${backgroundColor};
      border-color: ${borderColor};
      margin-top: ${mode === "outlined" ? "-2px" : "2px"};
      .mat-menu-item {
        color: ${color};
      }
    `;
    }
    /**
     * @return {?}
     */
    getStylesForDarkTheme() {
        return css `
      ${this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode)}

      .mat-menu-item {
        &:hover {
          color: black;
          background: var(--darkWhite);
        }
        &:active {
          color: white;
          background: var(--darkGrey);
        }
      }
    `;
    }
    /**
     * @return {?}
     */
    getStylesForLightTheme() {
        return css `
      background-color: var(--black);
      border-bottom-left-radius: 2px;
      border-bottom-right-radius: 2px;
      border-top-left-radius: 0px;
      border-top-right-radius: 0px;
      max-width: ${this.width}px;
      border: ${this.mode === 'outlined' ? '2px solid' : 'none'};
      ${this.getBackgroundColorBaseOnModeAndTheme("light", this.mode)}
      .mat-menu-item {
        &:hover {
          background: var(--darkWhite);
          color: var(--black);
        }
        &:active {
          background: var(--lightGrey);
        }
      }
      &.basic {
        background-color: var(--black);
        .mat-menu-content {
          .mat-menu-item {
            color: var(--white);
            &:hover {
              background: var(--darkWhite);
              color: var(--black);
            }
            &:active {
              background: var(--lightGrey);
              color: var(--black);
            }
          }
        }
      }
    `;
    }
    /**
     * @return {?}
     */
    setWidth() {
        return css `
      .mat-menu-content {
        ${this.getStylesForTheme(this.theme)};
        padding-top: 0px;
        padding-bottom: 0px;
        width:${this.width}px;

      }
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    setDxcMenuOptionsStyle(inputs) {
        return css `
      border: ${this.mode === "outlined" ? "2px solid" : "transparent"};
      border-color: ${this.theme === "dark" ? "white" : "black"};
      .mat-menu-content {
        ${this.getStylesForTheme(this.theme)};
        padding-top: 0px;
        padding-bottom: 0px;
        width: ${this.width};
        max-width: ${this.width};
      }
      max-width: none;
      ${this.calculateWidth(inputs)};
      min-width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    isMenuOpened() {
        this.arrowClass = this.arrowClass === "down" ? "up" : "down";
        this.menuOpened = this.menuOpened === "opened" ? "closed" : "opened";
    }
    /**
     * @param {?} option
     * @return {?}
     */
    selectedOption(option) {
        this.selectOption.emit(option.value);
    }
    /**
     * @return {?}
     */
    hasOptionsOnlyIcons() {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            option => option.iconSrc && !option.label));
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css `
        width: unset;
      `;
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      ${this.calculateWidth(inputs)}
      align-items: center;

      .icon-before {
        img {
          width: 20px;
          height: 20px;
          margin-right: 10px;
        }
      }
      .icon-after {
        img {
          width: 20px;
          height: 20px;
          margin-left: 10px;
        }
      }
      opacity: 1;
      .menu-buttom-label {
        font-size: 16px;
        text-overflow: ellipsis;
        overflow: hidden;
        text-align: left;
        letter-spacing: 0.49px;
        flex-grow: 1;
        opacity: 1;
        vertical-align: middle;
        ${this.calculateWidth(inputs)}
      }

      .dxc-arrow {
        width: 0;
        height: 0;
        border-left: 5px solid transparent;
        border-right: 5px solid transparent;
        margin: 0 4px;
      }
      .mat-button {
        border: 2px solid black;
      }
      .mat-button-wrapper {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 100%;
        & > div:first-child {
          overflow: hidden;
          text-overflow: ellipsis;
          align-items: center;
          display: flex;
          width: 100%;
        }
      }
      .icon-after span.mat-button-wrapper > div:first-child {
        display: flex;
        flex-grow: unset;
        flex-direction: row-reverse;
        align-items: center;
        width: 100%;
      }
      .mat-select-arrow-wrapper {
        display: table-cell;
        vertical-align: middle;
      }

      .menu-buttom-label-wrapper {
        ${this.calculateWidth(inputs)}
        min-height: 46px;
        padding-left: 13px;
        padding-right: 13px;
        border-radius: 2px;
        display: inline-flex;
        ${this.utils.getMargins(inputs.margin)}
        &.onlyIcon {
          width: unset !important;
          padding: 10px 15px;
        }

        &.menu-opened {
          border-bottom-left-radius: 0px;
          border-bottom-right-radius: 0px;
        }

      }
      .option.mat-menu-item {
        background-color: #fabada;
      }
    `;
    }
}
DxcDropdownComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-dropdown",
                changeDetection: ChangeDetectionStrategy.OnPush,
                template: "<button\r\n#dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\"\r\n>\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \"\r\n>\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\"\r\n  >\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-align:center;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white) 0 0 no-repeat padding-box;border:2px solid var(--black)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite)}:host.dxc-light .menu-buttom-label{color:var(--black)}:host.dxc-light .arrow-down{border-top:5px solid var(--black)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black)}:host.dxc-light button.mat-button.basic{background-color:var(--black);color:var(--white);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite);color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey);color:var(--black)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white);background:var(--black)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack)}:host.dxc-dark .menu-buttom-label{color:var(--white)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white)}:host.dxc-dark button.mat-button.basic{background-color:var(--white);color:var(--black);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black);background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white);background:var(--darkGrey)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black)}"]
            }] }
];
/** @nocollapse */
DxcDropdownComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcDropdownComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    theme: [{ type: Input }],
    options: [{ type: Input }],
    disableRipple: [{ type: Input }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    optionsIconPosition: [{ type: Input }],
    mode: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    showCaret: [{ type: Input }],
    iconSrc: [{ type: Input }],
    label: [{ type: Input }],
    selectOption: [{ type: Output }],
    dropdownButton: [{ type: ViewChild, args: ["dropdownButton", { static: true },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dropdown/dxc-dropdown.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCDropdownModule {
}
DXCDropdownModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcDropdownComponent],
                imports: [CommonModule, MatMenuModule, MatButtonModule],
                exports: [DxcDropdownComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-footer/dxc-footer.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcFooterComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.defaultInputs = new BehaviorSubject({
            socialLinks: {},
            bottomLinks: {},
            copyright: "",
            logoSrc: null,
            margin: null,
            padding: null
        });
        this.footerHeaderStyle = css `
    display: flex;
    justify-content: space-between;
  `;
        this.socialIconsStyle = css `
    display: flex;
    align-items: center;
  `;
        this.socialIconStyle = css `
    display: inline-flex;
  `;
        this.socialIconImageStyle = css `
    display: inline-flex;
    height: 25px;
    width: 25px;
  `;
        this.socialLinksStyle = css `
    display: inline-flex;
    margin-left: 15px;
    &:first-child {
      margin-left: 0px;
    }
  `;
        this.bottomLinkStyle = css `
    text-decoration: none;
    color: var(--white);
    font-size: 12px;
  `;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.innerWidth = window.innerWidth;
        this.childComponentsStyle = `${this.setChildComponentsStyle(this.defaultInputs.getValue())}`;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerContainerStyle = `${this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive)}`;
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
        this.bottomLinksLength = this.bottomLinks.length - 1;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.footerContainerStyle = `${this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive)}`;
        this.childComponentsStyle = `${this.setChildComponentsStyle(this.defaultInputs.getValue())}`;
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
        this.bottomLinksLength = this.bottomLinks.length - 1;
    }
    /**
     * @return {?}
     */
    getLogoDxc() {
        return "../../assets/dxc_logo_wht.png";
    }
    /**
     * @param {?} input
     * @param {?} responsive
     * @return {?}
     */
    setFooterContainerStyle(input, responsive) {
        return css `
      padding: ${responsive ? "20px" : "20px 60px 20px 20px"};
      font-family: "Open Sans", sans-serif;
      background-color: var(--black);
      ${this.utils.getTopMargin(input.margin)}
    `;
    }
    /**
     * @return {?}
     */
    setFooterHeaderStyle() {
        return css `
      display: flex;
      justify-content: space-between;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    setChildComponentsStyle(inputs) {
        return css `
      min-height: 15px;
      color: #fff;
      overflow: hidden;
      ${this.utils.getPaddings(inputs.padding)}
    `;
    }
    /**
     * @param {?} responsive
     * @return {?}
     */
    setFooterFooterStyle(responsive) {
        return css `
      display: flex;
      justify-content: space-between;
      flex-direction: ${responsive ? "column" : "row"};
      align-items: ${responsive ? "center" : "flex-end"};

      .copyrightStyle {
        color: var(--white);
        font-size: 12px;
        max-width: ${responsive ? "100%" : "40%"};
        width: ${responsive ? "100%" : "40%"};
        text-align: ${responsive ? "center" : "right"};
      }

      .bottomLinksStyle {
        padding-top: 6px;
        border-top: 2px solid var(--yellow);
        display: inline-flex;
        flex-wrap: wrap;
        max-width: ${responsive ? "100%" : "60%"};
        width: ${responsive ? "100%" : "60%"};
        text-align: ${responsive ? "center" : ""};
        margin: ${responsive ? "40px 0 40px 0" : ""};
        .point {
          margin: 0px 10px;
          color: white;
        }
        a {
          text-decoration: none;
          color: var(--white);
          font-size: 12px;
        }
      }
    `;
    }
}
DxcFooterComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-footer",
                template: "<div theme [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                providers: [CssUtils],
                styles: [".defaultImgLogo{content:url(../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
            }] }
];
/** @nocollapse */
DxcFooterComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcFooterComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    socialLinks: [{ type: Input }],
    bottomLinks: [{ type: Input }],
    copyright: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    logoSrc: [{ type: Input }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-footer/dxc-footer.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCFooterModule {
}
DXCFooterModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcFooterComponent],
                imports: [CommonModule, MatToolbarModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })],
                exports: [DxcFooterComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-header/dxc-header.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcHeaderComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.theme = "light";
        this.onClick = new EventEmitter();
        this.isResponsive = false;
        this.isMenuVisible = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            underline: false,
            logoSrc: null,
            margin: null,
            padding: null,
            isResponsive: false,
            isMenuVisible: false,
            innerWidth
        });
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    updateCss() {
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }))}`;
        this.responsiveMenu = `${this.getResponsiveMenuStyle(Object.assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }))}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.innerWidth = window.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet && !this.isResponsive) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    showMenu() {
        this.isMenuVisible = !this.isMenuVisible;
        this.updateCss();
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    getBottomMargin(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin-bottom: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-bottom: ${spaces[margin["bottom"]]};
        `
                : css `
          margin-bottom: 0px;
        `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.updateCss();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} isMenuVisible
     * @return {?}
     */
    checkMenuVisible(isMenuVisible) {
        return css `
      transform: ${isMenuVisible ? "translateX(0)" : "translateX(100vw)"};
      opacity: ${isMenuVisible ? "1" : "0.96"};
    `;
    }
    /**
     * @private
     * @param {?} theme
     * @return {?}
     */
    getThemeLogo(theme) {
        if (theme === "light") {
            return css `
        .mat-toolbar-row {
          background: var(--black);
          color: var(--white);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--white);
            color: var(--black);
          }
          border-bottom: 2px solid var(--black);
        }
      `;
        }
        else {
            return css `
        .mat-toolbar-row {
          background: var(--white);
          color: var(--black);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--black);
            color: var(--white);
          }
          border-bottom: 2px solid var(--white);
        }
      `;
        }
    }
    /**
     * @return {?}
     */
    getLogoDxc() {
        if (this.theme === 'light') {
            return this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
        else {
            return !this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: block;
      width: 100%;
      ${this.getBottomMargin(inputs.margin)}
      .headerAnchor {
        display: flex;
      }
      .mat-toolbar {
        font-size: unset;
        .mat-toolbar-row {
          min-height: 64px;
        }
        &.underlined {
          min-height: 62px;
          .mat-toolbar-row {
            min-height: 62px;
          }
        }
      }
      mat-toolbar-row.mat-toolbar-row,
      .mat-toolbar-row {
        padding: 0 0px 0 20px;
        display: flex;
        justify-content: space-between;
        height: auto;
      }
      ${this.getThemeLogo(inputs.theme)}
      .dxc-logo,
        img {
          max-height: 32px;
          width: auto;
          vertical-align: middle;

          &:hover {
            cursor: pointer;
          }
      }
      .content {
        display: flex;
        justify-content: flex-end;
        align-items: center;
        flex-wrap: wrap;
        width: 100%;
        overflow: hidden;
        font-family: "Open Sans", sans-serif;
        ${this.utils.getPaddings(inputs.padding)}
      }

      .hamburger {
        padding: ${this.utils.getPaddings(inputs.padding)};
        .hamburgerItem {
          display: flex;
          flex-direction: column;
          justify-content: center;
          align-items: center;
          width: 54px;
          &:hover {
            cursor: pointer;
            background-color: ${(inputs.theme === "light" &&
            inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--lightGrey)"
            : "var(--darkGrey)"};
          }
          .hamburgerIcon {
            width: 24px;
            height: 24px;
            svg path {
              fill: ${(inputs.theme === "light" && inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--black)"
            : "var(--white)"};
            }
          }
          .hamburgerTitle {
            font-size: 10px;
            text-transform: uppercase;
            font-weight: 600;
            line-height: 14px;
          }
        }
      }
      .overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100vw;
        height: 100vh;
        background-color: #000000b3;
        visibility: ${inputs.isMenuVisible ? "visible" : "hidden"};
        opacity: ${inputs.isMenuVisible ? "1" : "0"};
        display: ${inputs.innerWidth <= responsiveSizes.mobileLarge
            ? "none"
            : ""};
        transition: opacity 0.2s 0.2s ease-in-out;
        z-index: 900;
      }
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getResponsiveMenuStyle(inputs) {
        return css `
      display: flex;
      flex-direction: column;
      align-items: flex-start;
      justify-content: space-evenly;
      background-color: var(--lightGrey);
      position: fixed;
      top: 0;
      right: 0;
      z-index: 1000;

      color: var(--black);
      width: ${inputs.innerWidth <= responsiveSizes.laptop &&
            inputs.innerWidth > responsiveSizes.mobileLarge
            ? "calc(60vw - 40px)"
            : "calc(100vw - 40px)"};
      height: 100vh;
      padding: 20px;

      ${this.checkMenuVisible(inputs.isMenuVisible)}
      transition-property: transform, opacity;
      transition-duration: 0.6s;
      transition-timing-function: ease-in-out;

      justify-content: flex-start;

      .responsiveMenu-Header {
        display: flex;
        flex-direction: row;
        width: 100%;
        .closeIcon {
          display: flex;
          justify-content: flex-end;
          width: 100%;
          &:hover {
            cursor: pointer;
          }
        }
      }

      .menuContent {
        display: flex;
        flex-direction: column;
      }
    `;
    }
}
DxcHeaderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-header",
                template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\" theme>\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div theme [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n    <!-- <ng-container *ngTemplateOutlet=\"contentTpl\"></ng-container> -->\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n<!-- <ng-template #contentTpl><ng-content></ng-content></ng-template> -->\r\n",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcHeaderComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcHeaderComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    theme: [{ type: Input }],
    underline: [{ type: Input }],
    logoSrc: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    onClick: [{ type: Output }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-header/dxc-header.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCHeaderModule {
}
DXCHeaderModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcHeaderComponent],
                imports: [
                    CommonModule,
                    MatToolbarModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcHeaderComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-table/dxc-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTableComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.defaultInputs = new BehaviorSubject({});
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      div {
        ${this.utils.getMargins(inputs.margin)}
      }  

      table {
        border-collapse: collapse;
        width: 100%;
      
        & tr {
          border-bottom: 1px solid var(--lightGrey);
        }

        & td {
          color: var(--darkGrey);
          min-height: 48px;
        }

        & th {
          padding: 16px 20px 16px 40px;
          min-height: 60px;
        }

        & td {
          padding: 14px 20px 12px 40px;
        }

        & th {
          text-align: left;
          text-transform: uppercase;
          font-size: 14px;
          font-weight: 100;
          background-color: var(--black);
          color: var(--white);
        }

        & th:first-child {
          border-radius: 4px 0px 0px 0px;
        }

        & th:nth-child(3) {
          border-radius: 0px 4px 0px 0px;
        }

      }
    `;
    }
}
DxcTableComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-table",
                template: "<div>\r\n    <table theme>\r\n        <ng-content></ng-content>\r\n    </table>\r\n</div>",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcTableComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcTableComponent.propDecorators = {
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-table/dxc-table.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTableModule {
}
DxcTableModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcTableComponent],
                imports: [
                    CommonModule,
                    MatButtonModule,
                    MatIconModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcTableComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tag/dxc-tag.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTagComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isHovered = false;
        this.onClick = new EventEmitter();
        this.isClickDefined = false;
        this.defaultInputs = new BehaviorSubject({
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
        this.tagLabel = css `
    padding: 0px 30px;
    font-size: 14px;
    text-transform: uppercase;
    letter-spacing: 1px;
    color: black;
    flex-grow: 1;
    text-align: center;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  `;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isClickDefined = this.onClick.observers.length > 0;
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
        this.styledLink = this.getStyledLink();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @return {?}
     */
    mouseEnter() {
        this.isHovered = true;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @return {?}
     */
    mouseLeave() {
        this.isHovered = false;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @return {?}
     */
    getShadowDepth() {
        return (this.isHovered && (this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined))) ? '2' : '1';
    }
    /**
     * @return {?}
     */
    getStyledLink() {
        return css `text-decoration: none`;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setDxcTagDynamicStyle(input) {
        return css `
      display: inline-flex;
      ${this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined) ? css `cursor: pointer` : css `cursor: unset`};
      ${this.utils.getMargins(input.margin)};
    `;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setTagContentDynamicStyle(input) {
        return css `
      display: inline-flex;
      align-items: center;
      background-color: white;
      ${this.utils.calculateWidth(this.sizes, input)};
      ${input.labelPosition && input.labelPosition != null && input.labelPosition === "before" ? css `flex-direction: row-reverse` : css `flex-direction: row`};
    `;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setIconContainerDynamicStyle(input) {
        return css `
        display: inline-flex;
        width: 48px;
        justify-content: center;
        ${input.iconBgColor ? css `background:  ${input.iconBgColor}` : css `background:black`}
    `;
    }
}
DxcTagComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-tag',
                template: "<div [class]=\"styleDxcTag\" (mouseenter) =\"mouseEnter()\"  (mouseleave) =\"mouseLeave()\" \r\n      (click)=\"onClickHandler($event)\">\r\n    <dxc-box *ngIf=\"linkHref == null\" [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n        <div [class]=\"tagContent\">\r\n                <div [class]=\"iconContainer\">\r\n                    <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                </div>\r\n                <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                    {{label}}\r\n                </div>\r\n        </div>\r\n    </dxc-box>\r\n    <div *ngIf=\"linkHref!=null\">\r\n        <a [class]=\"styledLink\" href=\"{{linkHref}}\">\r\n            <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n                <div [class]=\"tagContent\">\r\n                        <div [class]=\"iconContainer\">\r\n                            <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                        </div>\r\n                        <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                            {{label}}\r\n                        </div>\r\n                </div>\r\n            </dxc-box>\r\n        </a>\r\n    </div>\r\n</div>",
                providers: [CssUtils],
                styles: [".tagIcon{padding:10px 12px;height:23px}"]
            }] }
];
/** @nocollapse */
DxcTagComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcTagComponent.propDecorators = {
    size: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconBgColor: [{ type: Input }],
    label: [{ type: Input }],
    labelPosition: [{ type: Input }],
    linkHref: [{ type: Input }],
    margin: [{ type: Input }],
    onClick: [{ type: Output }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tag/dxc-tag.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTagModule {
}
DxcTagModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcTagComponent],
                imports: [
                    CommonModule,
                    MatIconModule,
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-progressbar/dxc-progressbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcProgressbarComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.mode = "indeterminate";
        this.theme = "light";
        this.overlay = false;
        this.isLight = true;
        this.isDark = false;
        this.isAbsolute = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            showValue: false,
            mode: "large"
        });
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.mode = "determinate";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      .backOverlay {
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          position: fixed;
          opacity: 1;
          ${inputs.overlay
            ? css `
                background-color: rgba(0, 0, 0, 0.7);
              `
            : css `
                background-color: transparent;
              `}
          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
        }
    `;
    }
}
DxcProgressbarComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-progressbar",
                template: "<div class=\"progressContainer\" theme [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;top:0;left:0;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;position:fixed;z-index:3120;display:-webkit-box;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:-webkit-box;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:-webkit-inline-box;display:inline-flex;-webkit-box-pack:end;justify-content:flex-end;width:5%}", ":host.light{color:var(--white)}:host.light .notOverlayed{color:var(--black)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white)}:host.dark .notOverlayed{color:var(--white)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
            }] }
];
/** @nocollapse */
DxcProgressbarComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcProgressbarComponent.propDecorators = {
    theme: [{ type: Input }],
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    isAbsolute: [{ type: HostBinding, args: ["class.absolute",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-progressbar/dxc-progressbar.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcProgressbarModule {
}
DxcProgressbarModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcProgressbarComponent],
                imports: [CommonModule, MatProgressBarModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })],
                exports: [DxcProgressbarComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-radio/dxc-radio.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcRadioComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
        this.checkedChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
        this.checkedChange.emit(event.source.checked);
    }
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    setTextAlign(labelPosition) {
        if (labelPosition === "before") {
            return css `
        text-align: end;
      `;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;

      ${this.utils.getMargins(inputs.margin)}
      ${this.calculateWidth(inputs)}
      mat-radio-button {
        width: 100%;
        .mat-radio-label {
          white-space: normal;
          .mat-radio-label-content {
            padding: 0px !important;
            width: calc(100% - 50px);
            ${this.setTextAlign(inputs.labelPosition)}
          }
          .mat-radio-required {
            margin-right: 1px;
          }
          display: inline-flex;
          align-items: center;

          .mat-radio-container {
            ${inputs.labelPosition === "after"
            ? css `
                margin-right: 15px;
                margin-left: 15px;
                margin-top: 10px;
                margin-bottom: 10px;
              `
            : inputs.labelPosition === "before"
                ? css `
                margin-left: 15px;
                margin-right: 15px;
                margin-top: 10px;
                margin-bottom: 10px;
              `
                : css ``}

            .mat-radio-frame {
              border-radius: 4px;
            }
          }
        }

        &.mat-radio-disabled {
          .mat-radio-label {
            cursor: not-allowed;
          }
        }
      }
    `;
    }
}
DxcRadioComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-radio",
                template: "<mat-radio-button\r\n  theme\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"checked\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                providers: [CssUtils],
                styles: [":host.light{display:-webkit-inline-box;display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:-webkit-inline-box;display:inline-flex;-webkit-box-align:center;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow);background-color:var(--yellow)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey)}"]
            }] }
];
/** @nocollapse */
DxcRadioComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcRadioComponent.propDecorators = {
    checked: [{ type: Input }],
    theme: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    required: [{ type: Input }],
    labelPosition: [{ type: Input }],
    checkedChange: [{ type: Output }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-radio/dxc-radio.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcRadioModule {
}
DxcRadioModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcRadioComponent],
                imports: [
                    BrowserModule,
                    FormsModule,
                    MatRadioModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcRadioComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSelectComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
        this.valueChange = new EventEmitter();
        this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
        //Auxiliar property used to get iconSRC for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        //The value is not the correct valur to display. Use label instead
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.getIconAndLabelByValue(this.value);
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        this.value = $event.value;
        this.getIconAndLabelByValue(this.value);
        this.valueChange.emit(this.value);
    }
    /**
     * @return {?}
     */
    hasOptionsOnlyIcons() {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            option => option.iconSrc && !option.label));
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    getIconAndLabelByValue(value) {
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        const multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        value => {
            if (this.options[value - 1]) {
                this.iconsToShow.push(this.options[value - 1].iconSrc);
                this.labeltoShow.push(this.options[value - 1].label);
            }
        }));
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.calculateWidth(this.sizes, inputs)}
    `;
    }
}
DxcSelectComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-select",
                template: "<mat-form-field theme>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select\r\n    theme\r\n    disableOptionCentering\r\n    [panelClass]=\"\r\n      onlyHasIcons && !multiple\r\n        ? 'dxc-panel-select-class panel-icons'\r\n        : !onlyHasIcons && multiple\r\n        ? 'dxc-panel-select-class multiple'\r\n        : onlyHasIcons && multiple ? 'dxc-panel-select-class panel-icons multiple' : 'dxc-panel-select-class'\r\n    \"\r\n    (selectionChange)=\"valueChanged($event)\"\r\n    [disableRipple]=\"disableRipple\"\r\n    [required]=\"required\"\r\n    [disabled]=\"disabled\"\r\n    [multiple]=\"multiple\"\r\n    [value]=\"value\"\r\n  >\r\n    <mat-select-trigger theme>\r\n      <ng-container *ngIf=\"value && onlyHasIcons\">\r\n        <div *ngFor=\"let icon of iconsToShow\">\r\n          <img src=\"{{ icon }}\" />\r\n        </div>\r\n      </ng-container>\r\n\r\n      <div\r\n        *ngIf=\"value && !onlyHasIcons\"\r\n        [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n      >\r\n        <img *ngIf=\"iconsToShow[0] && !this.multiple && iconsToShow.length === 1\" src=\"{{ iconsToShow[0] }}\" />\r\n        <span>{{ labeltoShow }}</span>\r\n    </div>\r\n    </mat-select-trigger>\r\n\r\n    <mat-option\r\n      theme\r\n      *ngFor=\"let option of options; index as i\"\r\n      value=\"{{ option.value }}\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    >\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{value}}\" />\r\n</mat-form-field>\r\n",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;-webkit-box-align:center;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey)}:host mat-select-trigger{display:-webkit-box;display:flex}:host mat-select-trigger div{display:-webkit-box;display:flex}:host mat-select-trigger div.icon-after{-webkit-box-pack:end;justify-content:flex-end;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:-webkit-box;display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-pack:end;justify-content:flex-end;display:-webkit-box!important;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}::ng-deep .cdk-overlay-pane{-webkit-transform:translateX(0)!important;transform:translateX(0)!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey)}"]
            }] }
];
/** @nocollapse */
DxcSelectComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSelectComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    onlyHasIcons: [{ type: HostBinding, args: ["class.select-icons",] }],
    theme: [{ type: Input }],
    multiple: [{ type: Input }],
    value: [{ type: Input }],
    options: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    label: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    valueChange: [{ type: Output }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCSelectModule {
}
DXCSelectModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcSelectComponent],
                imports: [
                    CommonModule,
                    MatSelectModule,
                    MatFormFieldModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcSelectComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSliderComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
        this.dragEnd = new EventEmitter();
        this.valueChange = new EventEmitter();
        this.inputBlur = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let newValue;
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
    }
    /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    mouseUp($event) {
        this.dragEnd.emit(this.value || this.input.nativeElement.value);
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlur($event) {
        this.inputBlur.emit($event.target.value);
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: flex;
      align-items: center;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      &.disabled {
        cursor: not-allowed;
        input {
          cursor: not-allowed;
        }
      }
      .disabled-span {
        opacity: 0.54;
      }
      mat-slider {
        flex-grow: 1;

        .mat-slider-ticks-container {
          height: 4px;
          top: -1px;
        }
        .mat-slider-track-wrapper,
        .mat-slider-track-background,
        .mat-slider-wrapper {
          height: 1px;
          background-color: var(--lightGrey);
        }
        .mat-slider-track-background {
          opacity: 0.54;
        }

        &:not(.mat-slider-disabled) {
          &.mat-slider-sliding {
            .mat-slider-thumb {
              cursor: grabbing;
              transform: scale(1);
            }
          }
          &.cdk-focused:not(.mat-slider-sliding) {
            .mat-slider-thumb {
              transform: scale(0.7);
            }
            .mat-slider-focus-ring {
              transform: scale(1.4);
            }
          }
          &.mat-slider-has-ticks {
            .mat-slider-ticks {
              opacity: 1 !important;
            }
          }
        }

        &.mat-slider-disabled {
          .mat-slider-thumb {
            transform: scale(0.7) !important;
          }
        }
      }
      mat-form-field {
        width: 42px;
        margin-left: 15px;
        &.mat-form-field-disabled {
          opacity: 0.54;
        }

        .mat-form-field-infix {
          padding: 0px;
          border-top-width: 0px;
        }
      }

      span,
      input {
        font-size: 16px;
      }
    `;
    }
}
DxcSliderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-slider",
                template: "<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ minValue }}</span>\r\n<mat-slider\r\n  theme\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value] =\"value\"\r\n  [tickInterval] = \"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ maxValue }}</span>\r\n<mat-form-field [appearance]=\"'standard'\" [style.display]=\"showInput ? 'block' : 'none'\" [class.required] = \"required\">\r\n  <input\r\n    matInput\r\n    #input\r\n    [type] = \"'number'\"\r\n    [max] = \"maxValue\"\r\n    [min] = \"minValue\"\r\n    (input) = \"valueChanged($event)\"\r\n    (blur) = \"onBlur($event)\"\r\n    [name]=\"name\"\r\n    [value] =\"value\"\r\n    [disabled]=\"disabled\"\r\n    [required]=\"required\" \r\n  />\r\n</mat-form-field>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7)!important;transform:scale(.7)!important;border-color:var(--lightGrey)!important;background-color:var(--lightGrey)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7);transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{-webkit-transform:scale(1.4);transform:scale(1.4);opacity:.3;background-color:var(--white)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}"]
            }] }
];
/** @nocollapse */
DxcSliderComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSliderComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    minValue: [{ type: Input }],
    maxValue: [{ type: Input }],
    step: [{ type: Input }],
    showLimitsValues: [{ type: Input }],
    showInput: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    dragEnd: [{ type: Output }],
    valueChange: [{ type: Output }],
    inputBlur: [{ type: Output }],
    input: [{ type: ViewChild, args: ["input", { static: true },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSliderModule {
}
DxcSliderModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcSliderComponent],
                imports: [
                    CommonModule,
                    MatSliderModule,
                    MatInputModule,
                    MatFormFieldModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcSliderComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-spinner/dxc-spinner.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSpinnerComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            showValue: false,
            mode: "large"
        });
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.type = "determinate";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
    `;
    }
}
DxcSpinnerComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-spinner",
                template: "<div theme class=\"spinnerContainer\" [ngClass] = \"{'overlayed': mode === 'overlay', 'smaller': mode === 'small', 'larger': mode === 'large'}\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    *ngIf=\"mode === 'overlay'\"\r\n  ></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode!=='small'\" [ngClass]=\"{'notOverlayed': mode !== 'overlay'}\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{label}}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">{{ value }}%</p>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;width:100vw;display:-webkit-box;display:flex;position:fixed;top:0;left:0;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;z-index:312}:host .spinnerContainer{height:inherit;width:inherit;position:relative;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center}:host .spinnerContainer .backOverlay{width:100vw;height:100vh;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);position:fixed;top:0;left:0}:host .spinnerContainer.overlayed{width:140px;height:140px}:host .spinnerContainer.notOverlayed{height:auto;width:auto;position:fixed;top:0;left:0;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep svg{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{position:absolute;margin:0 auto;display:block;width:110px;font-size:12px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{width:100%;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;text-align:center;text-transform:uppercase}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}", ":host.light .spinnerContainer .backOverlay{background-color:#000000b3}:host.light .spinnerContainer .labelsContainer{color:var(--white)}:host.light .spinnerContainer .labelsContainer.notOverlayed{color:var(--black)}:host.light .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.light .mat-progress-spinner.spinner ::ng-deep circle,:host.light .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}", ":host.dark .spinnerContainer .backOverlay{background-color:#000000B3}:host.dark .spinnerContainer .labelsContainer{color:var(--white)}:host.dark .spinnerContainer .labelsContainer.overlayed{color:var(--white)}:host.dark .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.dark .mat-progress-spinner.spinner ::ng-deep circle,:host.dark .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}"]
            }] }
];
/** @nocollapse */
DxcSpinnerComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSpinnerComponent.propDecorators = {
    theme: [{ type: Input }],
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    mode: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    isOverlayed: [{ type: HostBinding, args: ["class.overlay",] }],
    isSmall: [{ type: HostBinding, args: ["class.small",] }],
    isLarge: [{ type: HostBinding, args: ["class.large",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-spinner/dxc-spinner.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSpinnerModule {
}
DxcSpinnerModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcSpinnerComponent],
                imports: [
                    CommonModule,
                    MatProgressSpinnerModule,
                    MatIconModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcSpinnerComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-switch/dxc-switch.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSwitchComponent {
    /**
     * @param {?} utils
     * @param {?} themeService
     */
    constructor(utils, themeService) {
        this.utils = utils;
        this.themeService = themeService;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
        this.checkedChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
        this.checkedChange.emit(event.checked);
    }
    /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    calculateWidth(margin, size) {
        if (size === "fillParent") {
            return css `
        width: ${this.sizes[size]};
      `;
        }
        return css `
      width: ${this.sizes[size]};
    `;
    }
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    setTextAlign(labelPosition) {
        if (labelPosition === "before") {
            return css `
        text-align: end;
      `;
        }
    }
    /**
     * @return {?}
     */
    setBarColor() {
        /** @type {?} */
        const color = this.themeService.getActiveTheme().properties["--darkGrey"] + "66";
        return css `
      background-color: ${color};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.calculateWidth(this.sizes, inputs)}
      display: inline-flex;
      mat-slide-toggle {
        margin-top: 5px;
        margin-bottom: 5px;
        display: inline-flex;
        height: auto;

        div.mat-slide-toggle-thumb {
          height: 24px;
          width: 24px;
          position: absolute;
          top: -3px;
          right: -2px;
        }
        div.mat-slide-toggle-bar {
          height: 12px;
          margin: 15px;
          ${this.setBarColor()}
        }
        span.mat-slide-toggle-content {
          white-space: normal;
          ${this.setTextAlign(inputs.labelPosition)}
        }
      }

      .mat-slide-toggle.mat-disabled {
        .mat-slide-toggle-label {
          cursor: not-allowed;
        }
        .mat-slide-toggle-thumb {
          cursor: not-allowed;
        }
      }
    `;
    }
}
DxcSwitchComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-switch",
                template: "<mat-slide-toggle\r\n  theme\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChange($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}"]
            }] }
];
/** @nocollapse */
DxcSwitchComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
];
DxcSwitchComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    checked: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    id: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    checkedChange: [{ type: Output }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-switch/dxc-switch.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSwitchModule {
}
DxcSwitchModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcSwitchComponent],
                imports: [
                    CommonModule,
                    MatSlideToggleModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcSwitchComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tab/dxc-tab.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTabComponent {
    /**
     * @param {?} cdRef
     */
    constructor(cdRef) {
        this.cdRef = cdRef;
        this.theme = "light";
        this.disabled = false;
        this.onClick = new EventEmitter();
        this.showDotIndicator = false;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        this.getLabelClass();
        if (this.matTab) {
            this.matTab.disabled = this.disabled;
            this.cdRef.detectChanges();
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.matTab.disabled = this.disabled;
    }
    /**
     * @return {?}
     */
    onClickHandler() {
        this.onClick.emit(this.id);
    }
    /**
     * @return {?}
     */
    getLabelClass() {
        if (this.iconSrc && this.label) {
            this.labelClass = "icon-text";
        }
        else if (!this.iconSrc) {
            this.labelClass = "only-text";
        }
        else {
            this.labelClass = "only-icon";
        }
    }
}
DxcTabComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tab",
                template: "<mat-tab [disabled]=\"disabled\">\r\n  <ng-template mat-tab-label>\r\n    <div [ngClass]=\"labelClass\" (click)=\"onClickHandler()\">\r\n      <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n      <div class=\"dxc-tab-label\">\r\n        <span>{{ label }}</span>\r\n      </div>\r\n    </div>\r\n  </ng-template>\r\n  <ng-content></ng-content>\r\n</mat-tab>\r\n"
            }] }
];
/** @nocollapse */
DxcTabComponent.ctorParameters = () => [
    { type: ChangeDetectorRef }
];
DxcTabComponent.propDecorators = {
    label: [{ type: Input }],
    theme: [{ type: Input }],
    iconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    id: [{ type: Input }],
    onClick: [{ type: Output }],
    matTab: [{ type: ViewChild, args: [MatTab, { static: false },] }]
};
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
class DxcTabsComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.allTabWithLabelAndIcon = false;
        //Default values
        this.mode = "filled";
        this.theme = "light";
        this.disableRipple = false;
        this.selectedIndex = 0;
        this.activeTabIndexChange = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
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
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    activeTabIndexChanged($event) {
        this.activeTabIndexChange.emit($event);
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.generateTabs();
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @private
     * @return {?}
     */
    generateTabs() {
        /** @type {?} */
        const matTabsFromQueryList = this.tabs.map((/**
         * @param {?} tab
         * @param {?} index
         * @return {?}
         */
        (tab, index) => {
            if (tab.label && tab.iconSrc) {
                this.allTabWithLabelAndIcon = true;
            }
            tab.id = index;
            return tab.matTab;
        }));
        /** @type {?} */
        const list = new QueryList();
        list.reset([matTabsFromQueryList]);
        this.tabGroup._tabs = list;
        this.tabGroup.ngAfterContentInit();
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .mat-tab-group {
        ${this.utils.getMargins(inputs.margin)}
      }
      .mat-tab-list .mat-tab-label {
        height: auto !important;
        max-width: 180px;
        padding-right: 20px;
        padding-left: 20px;
        opacity: 1;
        min-width: 180px;

        .mat-tab-label-content {
          font-size: 16px;
          display: inline-grid;
          text-align: -webkit-center;
          text-transform: uppercase;
          letter-spacing: 1.43px;
          z-index: 1;
          img {
            width: 22px;
            height: 22px;
          }
        }
        .icon-text {
          min-height: 78px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
        }
        .only-text {
          min-height: 48px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
        }
        .only-icon {
          .dxc-tab-label {
            margin-top: 4px;
            display: grid;
          }
        }

        &.mat-tab-disabled {
          opacity: 0.5 !important;
          cursor: not-allowed;
        }
      }
      .filled-tabs {
        .mat-tab-label {
          .dxc-tab-label span:not(.show-dot) {
            letter-spacing: 1.43px;
            opacity: 1;
            white-space: normal;
          }
          &:hover {
            opacity: 0.8;
          }
        }
      }
      &.label-icons {
        .mat-tab-list .mat-tab-label {
          height: 76px;
        }
      }
      .underlined-tabs {
        .mat-tab-label:not(.mat-tab-label-active) {
          opacity: 0.5;
        }
      }
    `;
    }
}
DxcTabsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tabs",
                template: "<mat-tab-group\r\n  theme\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  (selectedIndexChange)=\"activeTabIndexChanged($event)\"\r\n  [disableRipple] =\"disableRipple\"\r\n  [(selectedIndex)] = \"selectedIndex\">\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                providers: [CssUtils],
                styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:-ms-inline-grid;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:-ms-grid;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey)}"]
            }] }
];
/** @nocollapse */
DxcTabsComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcTabsComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    allTabWithLabelAndIcon: [{ type: HostBinding, args: ["class.label-icons",] }],
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    disableRipple: [{ type: Input }],
    margin: [{ type: Input }],
    selectedIndex: [{ type: Input, args: ["activeTabIndex",] }],
    activeTabIndexChange: [{ type: Output }],
    tabGroup: [{ type: ViewChild, args: [MatTabGroup, { static: true },] }],
    tabs: [{ type: ContentChildren, args: [DxcTabComponent,] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tabs.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTabsModule {
}
DxcTabsModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcTabsComponent, DxcTabComponent],
                imports: [
                    CommonModule,
                    MatInputModule,
                    MatTabsModule,
                    MatFormFieldModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcTabsComponent, DxcTabComponent],
                entryComponents: [MatTab, MatTabGroup]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTextInputComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.defaultInputs = new BehaviorSubject({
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
        this.formControl = new FormControl();
        this.matcher = new InvalidStateMatcher$1();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.value = $event.target.value;
        this.onChange.emit(this.value);
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.onBlur.emit($event.target.value);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit();
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;

      .prefixElement {
        margin-right: 12px;
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
      }

      textarea {
        min-height: 76px;
        max-height: 100px;
        ${this.utils.calculateMinWidth(this.sizes, inputs.margin)}
        max-width: 726px;
        &::-webkit-scrollbar {
          width: 3px;
        }
        &::-webkit-scrollbar-track {
          background-color: var(--lightGrey);
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: var(--darkGrey);
          border-radius: 3px;
        }
      }

      &.disabled {
        cursor: not-allowed;
      }
      .mat-form-field {
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
        }
        img {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
        }
      }

      .mat-form-field {
        &.mat-form-field-should-float {
          .mat-form-field-infix {
            padding-bottom: 7px;
          }
          mat-label {
            font-size: 15px;
          }
        }

        .mat-form-field-label-wrapper {
          display: flex;
          .mat-form-field-label {
            flex-direction: row-reverse;
            justify-content: flex-end;
            display: flex;
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }

        .mat-form-field-infix {
          padding-top: 6px;
        }
      }

      .mat-form-field-flex {
        align-items: center;
        .mat-form-field-infix {
          border-top: unset;
        }
      }
    `;
    }
}
DxcTextInputComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-text",
                template: "<mat-form-field theme [class.disabled]=\"disabled\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\"\r\n  >\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    [value]=\"value\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"'text'\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (input)=\"onChanged($event)\"\r\n  />\r\n  <textarea\r\n    *ngIf=\"multiline\"\r\n    matInput\r\n    [value]=\"value\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"'text'\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (input)=\"onChanged($event)\"\r\n  ></textarea>\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                providers: [CssUtils],
                styles: [":host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}"]
            }] }
];
/** @nocollapse */
DxcTextInputComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcTextInputComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }]
};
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
class InvalidStateMatcher$1 {
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher$1.prototype.invalid;
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/dxc-input-text.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCInputTextModule {
}
DXCInputTextModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcTextInputComponent],
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    MatInputModule,
                    MatFormFieldModule,
                    FormsModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcTextInputComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-toggle/dxc-toggle.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcToggleComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.disabled = false;
        this.disableRipple = false;
        this.iconPosition = "before";
        this.isLight = true;
        this.isDark = false;
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() { }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} size
     * @return {?}
     */
    setPadding(size) {
        if (size === "small") {
            return css `
        padding: 11px;
      `;
        }
        return css `
      padding: 12px 30px;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      mat-button-toggle {
        ${this.calculateWidth(inputs)}
        ${this.utils.getMargins(inputs.margin)}
        white-space: normal;
        .mat-button-toggle-button {
          display: flex;
          justify-content: center;
        }
        &.mat-button-toggle-disabled {
          opacity: 0.5;
          .mat-button-toggle-button {
            cursor: not-allowed;
          }
        }
        &.basic {
          border: none;
          height: 43px;
          .mat-button-toggle-button {
            ${this.setPadding(inputs.size)}
          }
        }
        &.outlined {
          border: 2px solid;
          height: 39px;
          .mat-button-toggle-button {
            ${this.setPadding(inputs.size)}
          }
        }

        .mat-button-toggle-label-content {
          line-height: 1;
          padding: 0px;
        }

        span.content {
          display: flex;
          align-items: center;
          font-size: 14px;
          font-family: "Open Sans", sans-serif;
          text-transform: uppercase;
          flex-direction: ${inputs.iconPosition === "after"
            ? "row-reverse"
            : "row"};
          &.icon-before {
            img.spaced {
              margin-right: 15px;
            }
          }
          &.icon-after {
            img.spaced {
              margin-left: 15px;
            }
          }
          img {
            width: 20px;
            height: 20px;
          }
        }
      }
    `;
    }
}
DxcToggleComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-toggle",
                template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  checked=\"{{selected}}\"\r\n  (change)=\"onClickHandler($event)\"\r\n  disabled=\"{{disabled}}\"\r\n  disableRipple=\"{{disableRipple}}\"\r\n  theme\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black);color:var(--yellow)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack);color:var(--yellow)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white);border-color:var(--white)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}"]
            }] }
];
/** @nocollapse */
DxcToggleComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcToggleComponent.propDecorators = {
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    disableRipple: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    selected: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    onClick: [{ type: Output }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-toggle/dxc-toggle.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCToggleModule {
}
DXCToggleModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcToggleComponent],
                imports: [
                    CommonModule,
                    MatButtonToggleModule,
                    ThemeModule.forRoot({
                        themes: [defaultTheme],
                        active: "default"
                    })
                ],
                exports: [DxcToggleComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-upload.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcUploadComponent {
    constructor() {
        this.files = [];
        this.uploadedFiles = [];
        this.newFile = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
    /**
     * @param {?} $event
     * @return {?}
     */
    addFiles($event) {
        /** @type {?} */
        const aux = this;
        Array.from($event).forEach((/**
         * @param {?} file
         * @return {?}
         */
        file => {
            this.getPreview(file);
        }));
    }
    /**
     * @param {?} file
     * @return {?}
     */
    getPreview(file) {
        /** @type {?} */
        const reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = (/**
         * @param {?} event
         * @return {?}
         */
        event => {
            if (!file.type.includes("image") || file.type.includes("image/svg")) {
                /** @type {?} */
                const fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = null;
                this.files.push(fileToPush);
            }
            else {
                /** @type {?} */
                const fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = event.target["result"];
                this.files.push(fileToPush);
            }
        });
    }
    /**
     * @return {?}
     */
    getFilesToUpload() {
        /** @type {?} */
        const aux = this;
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
            const fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["image"] = file.image;
            fileInfo["removeFile"] = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                const index = aux.files.indexOf(file, 0);
                if (index > -1) {
                    aux.files.splice(index, 1);
                }
            });
            return fileInfo;
        }));
    }
    /**
     * @return {?}
     */
    getUploadedFiles() {
        /** @type {?} */
        const aux = this;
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
            const fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["status"] = file.status;
            fileInfo["errorMessage"] = file.errorMessage;
            return fileInfo;
        }));
    }
    /**
     * @return {?}
     */
    getSuccessfullyUploadedFiles() {
        return this.files.filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status === "success";
        })).length;
    }
    /**
     * @return {?}
     */
    toUploadVisibility() {
        /** @type {?} */
        const pending = this.files.filter((/**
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
    }
    /**
     * @return {?}
     */
    uploadedVisibility() {
        /** @type {?} */
        const pending = this.files.filter((/**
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
    }
    /**
     * @return {?}
     */
    handleUpload() {
        /** @type {?} */
        const aux = this;
        this.files.forEach((/**
         * @param {?} file
         * @return {?}
         */
        file => {
            if (file.status === "pending") {
                file.status = "processing";
                this.uploadCallback(file)
                    .then((/**
                 * @return {?}
                 */
                () => {
                    file.status = "success";
                    aux.getUploadedFiles();
                }))
                    .catch((/**
                 * @param {?} err
                 * @return {?}
                 */
                err => {
                    file.status = "error";
                    file.errorMessage = err;
                    aux.getUploadedFiles();
                }))
                    .finally();
                this.getUploadedFiles();
            }
        }));
    }
}
DxcUploadComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-upload",
                template: "<dxc-transactions *ngIf=\"uploadedVisibility()\" [successfulCount]=\"getSuccessfullyUploadedFiles()\" [filesSummary]=\"uploadedFiles\"></dxc-transactions>\r\n<dxc-drag-and-drop *ngIf=\"toUploadVisibility()\" [summaryVisible]=\"uploadedVisibility()\" (onAddFile)=\"addFiles($event)\"></dxc-drag-and-drop>\r\n<dxc-files-to-upload *ngIf=\"!toUploadVisibility()\" [summaryVisible]=\"uploadedVisibility()\" [filesToUpload]=\"getFilesToUpload()\" (onAddFile)=\"addFiles($event)\" (upload)=\"handleUpload()\"></dxc-files-to-upload>",
                styles: [":host{box-shadow:0 3px 6px #00000029;width:100%;border-radius:4px;height:400px;display:-webkit-box;display:flex}"]
            }] }
];
DxcUploadComponent.propDecorators = {
    uploadCallback: [{ type: Input }]
};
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
class DxcDragAndDropComponent {
    constructor() {
        this.hoveringWithFile = false;
        this.onAddFile = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() {
        this.reduced = this.summaryVisible;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragOver(event) {
        this.hoveringWithFile = true;
        event.preventDefault();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragLeave(event) {
        this.hoveringWithFile = false;
        event.preventDefault();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    drop(event) {
        this.hoveringWithFile = false;
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onFileInput(event) {
        this.onAddFile.emit(event.target.files);
    }
}
DxcDragAndDropComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-drag-and-drop",
                template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey);margin-bottom:20px}"]
            }] }
];
DxcDragAndDropComponent.propDecorators = {
    onAddFile: [{ type: Output }],
    summaryVisible: [{ type: Input }],
    reduced: [{ type: HostBinding, args: ['class.reduced',] }]
};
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
class DxcFilesToUploadComponent {
    constructor() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
        this.overlay = false;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        this.reduced = this.summaryVisible;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragOver(event) {
        event.preventDefault();
        event.stopPropagation();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragLeave(event) {
        event.preventDefault();
        event.stopPropagation();
        this.overlay = false;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    addFiles(event) {
        this.onAddFile.emit(event);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    drop(event) {
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
        this.overlay = false;
    }
    /**
     * @return {?}
     */
    showOverlay() {
        this.overlay = true;
    }
    /**
     * @return {?}
     */
    handleUploadEvent() {
        this.upload.emit("upload");
    }
}
DxcFilesToUploadComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-files-to-upload",
                template: "<div\r\n  *ngIf=\"overlay\"\r\n  class=\"dropOverlay\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n></div>\r\n<dxc-files-preview [ngClass]=\"[summaryVisible === true ? 'summaryVisible': '']\" *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" [filesList]=\"filesToUpload\"></dxc-files-preview>\r\n<dxc-upload-buttons *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" (onAddFile)=\"addFiles($event)\" (upload)=\"handleUploadEvent()\"></dxc-upload-buttons>\r\n",
                styles: [":host{display:block;max-width:inherit;width:100%;height:400px}:host.reduced{max-width:65%}:host .dropOverlay{background-color:transparent;width:100%;height:400px;z-index:100;position:fixed}"]
            }] }
];
DxcFilesToUploadComponent.propDecorators = {
    filesToUpload: [{ type: Input }],
    onAddFile: [{ type: Output }],
    upload: [{ type: Output }],
    summaryVisible: [{ type: Input }],
    reduced: [{ type: HostBinding, args: ['class.reduced',] }]
};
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
class DxcFilesPreviewComponent {
    constructor() {
        this.showOverlay = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @param {?} event
     * @return {?}
     */
    dragEnter(event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    }
}
DxcFilesPreviewComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-files-preview",
                template: "<div class=\"previewContainer\" (dragenter)=\"dragEnter($event)\">\r\n  <div *ngFor=\"let file of filesList\">\r\n    <dxc-file-preview\r\n      [file]=\"file\"\r\n    ></dxc-file-preview>\r\n  </div>\r\n</div>\r\n",
                styles: [":host{display:block;width:inherit;height:calc(400px - 73px)}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}:host .previewContainer{overflow-y:auto;display:block;padding:20px;height:287px}"]
            }] }
];
DxcFilesPreviewComponent.propDecorators = {
    showOverlay: [{ type: Output }],
    filesList: [{ type: Input }]
};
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
class DxcFilePreviewComponent {
    constructor() {
        this.fileFormat = "default";
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        if (this.file.format.includes("image")) {
            this.fileFormat = "image";
        }
        else if (this.file.format.includes("video")) {
            this.fileFormat = "video";
        }
        else if (this.file.format.includes("audio")) {
            this.fileFormat = "audio";
        }
    }
    /**
     * @return {?}
     */
    onCloseHandler() {
        this.file.removeFile();
    }
}
DxcFilePreviewComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-file-preview",
                template: "<div class=\"info\">\r\n  <div class=\"previewImage\" *ngIf=\"!file.image\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'default'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M14 2H6c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6zM6 20V4h7v5h5v11H6z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'image'\"\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'video'\"\r\n    >\r\n      <path\r\n        d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'audio'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n  <img class=\"previewImage\" *ngIf=\"file.image\" [src]=\"file.image\" />\r\n  <div class=\"labels\">\r\n    <label class=\"fileName\">{{ file.name }}</label>\r\n    <label class=\"fileFormat\">{{ file.format }}</label>\r\n  </div>\r\n</div>\r\n\r\n<div class=\"removeIcon\" (click)=\"onCloseHandler()\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"41\"\r\n    height=\"41\"\r\n    viewBox=\"0 0 24 24\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n",
                styles: [":host{padding:25px 60px 25px 40px;display:-webkit-box;display:flex;-webkit-box-pack:justify;justify-content:space-between;border-bottom:1px solid var(--lightGrey)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite)}:host:hover .removeIcon{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;cursor:pointer}:host .info{display:-webkit-box;display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:-webkit-box;display:flex;-webkit-box-pack:center;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-pack:justify;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
            }] }
];
DxcFilePreviewComponent.propDecorators = {
    file: [{ type: Input }]
};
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
class DxcUploadButtonsComponent {
    constructor() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.showOverlay = new EventEmitter();
        this.margins = { right: "medium" };
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
    /**
     * @param {?} event
     * @return {?}
     */
    onFileInput(event) {
        this.onAddFile.emit(event.target.files);
    }
    /**
     * @return {?}
     */
    onUploadHandler() {
        this.upload.emit("upload");
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragEnter(event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    }
}
DxcUploadButtonsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-upload-buttons",
                template: "<div class=\"uploadButtons\" (dragenter)=\"dragEnter($event)\">\r\n  <div class=\"dragAndDropLabel\">\r\n      <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"24\"\r\n      height=\"24\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=#666666\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M3 13h2v-2H3v2zm0 4h2v-2H3v2zm2 4v-2H3c0 1.1.89 2 2 2zM3 9h2V7H3v2zm12 12h2v-2h-2v2zm4-18H9c-1.11 0-2 .9-2 2v10c0 1.1.89 2 2 2h10c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 12H9V5h10v10zm-8 6h2v-2h-2v2zm-4 0h2v-2H7v2z\"\r\n      />\r\n    </svg>\r\n    <label class=\"dragAreaLabel\">Drag and drop</label>\r\n  </div>\r\n  <dxc-button\r\n    (onClick)=\"fileInput.click()\"\r\n    mode=\"flat\"\r\n    label=\"Choose File\"\r\n  ></dxc-button>\r\n  <input\r\n    #fileInput\r\n    type=\"file\"\r\n    multiple=\"true\"\r\n    (change)=\"onFileInput($event)\"\r\n    style=\"display:none;\"\r\n  />\r\n  <dxc-button\r\n    (onClick)=\"onUploadHandler()\"\r\n    mode=\"rise\"\r\n    label=\"Upload\"\r\n    [margin]=\"margins\"\r\n    iconSrc=\"../../../assets/cloud_upload-24px.svg\"\r\n  ></dxc-button>\r\n</div>\r\n",
                styles: [":host{display:block}:host .dragAndDropLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey)}:host .uploadButtons{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:end;justify-content:flex-end}"]
            }] }
];
DxcUploadButtonsComponent.propDecorators = {
    onAddFile: [{ type: Output }],
    upload: [{ type: Output }],
    showOverlay: [{ type: Output }]
};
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
class DxcTransactionsComponent {
    constructor() {
        this.filesSummary = [];
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
}
DxcTransactionsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-transactions",
                template: "<div class=\"header\">\r\n  <span class=\"uploadedLabel\">Files uploaded</span>\r\n  <span class=\"successCount\"\r\n    ><span>{{ successfulCount }}</span> documents uploaded in total</span\r\n  >\r\n</div>\r\n<div *ngFor=\"let file of filesSummary; index as i\" class=\"filesSummary\">\r\n  <dxc-transaction  matTooltip=\"{{file.errorMessage}}\" [file]=\"file\" id=\"i\"></dxc-transaction>\r\n</div>\r\n",
                styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey)}:host .header .successCount span{font-weight:700}"]
            }] }
];
DxcTransactionsComponent.propDecorators = {
    filesSummary: [{ type: Input }],
    successfulCount: [{ type: Input }]
};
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
class DxcTransactionComponent {
    constructor() {
        this.fileFormat = "default";
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        if (this.file.format.includes("image")) {
            this.fileFormat = "image";
        }
        else if (this.file.format.includes("video")) {
            this.fileFormat = "video";
        }
        else if (this.file.format.includes("audio")) {
            this.fileFormat = "audio";
        }
    }
    /**
     * @return {?}
     */
    ngOnChanges() { }
}
DxcTransactionComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-transaction",
                template: "<div class=\"previewIcon\" [ngClass]=\"{ errorIcon: file.status == 'error' }\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'default'\"\r\n  >\r\n    <path\r\n      d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'image'\"\r\n  >\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    <path\r\n      d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n    />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'video'\"\r\n  >\r\n    <path\r\n      d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'audio'\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n    <path\r\n      d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n    />\r\n  </svg>\r\n</div>\r\n<span [ngClass]=\"{ errorLabel: file.status == 'error' }\" class=\"fileName\">{{\r\n  file.name\r\n}}</span>\r\n<dxc-spinner\r\n  class=\"fileStatus\"\r\n  *ngIf=\"file.status == 'processing'\"\r\n  [mode]=\"'small'\"\r\n></dxc-spinner>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'error'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#D0011B\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'success'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#50B50F\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n    <path d=\"M9 16.2L4.8 12l-1.4 1.4L9 19 21 7l-1.4-1.4L9 16.2z\" />\r\n  </svg>\r\n</div>\r\n",
                styles: [":host{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed)}"]
            }] }
];
DxcTransactionComponent.propDecorators = {
    file: [{ type: Input }]
};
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
class DXCUploadModule {
}
DXCUploadModule.decorators = [
    { type: NgModule, args: [{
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
                    CommonModule,
                    MatButtonModule,
                    MatTooltipModule,
                    DxcButtonModule,
                    DxcSpinnerModule,
                    BrowserAnimationsModule,
                    MatProgressSpinnerModule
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTabbedSectionComponent {
    constructor() {
        //input attributes
        this.tabsMode = "filled";
        this.tabsTheme = "light";
        this.disableTabsRipple = false;
        this.stickAtPx = 0;
        this.tabChange = new EventEmitter$1();
        this.selectecTab = 0;
        this.TABS_HEIGHT = 54;
        this.offset = 0;
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
        this.sectionTabGroup.activeTabIndexChange.subscribe((/**
         * @param {?} sectionId
         * @return {?}
         */
        sectionId => this.selectecTab = sectionId));
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    }
    /**
     * @param {?} section
     * @return {?}
     */
    scroll(section) {
        /** @type {?} */
        const topOfElement = document.getElementById(section).offsetTop - 1;
        window.scroll({ top: topOfElement - this.offset + 10, behavior: "smooth" });
    }
    /**
     * @param {?} sectionId
     * @return {?}
     */
    onSectionChange(sectionId) {
        if (sectionId !== undefined && sectionId !== null) {
            this.sectionTabGroup.selectedIndex = +sectionId;
        }
        else {
            this.sectionTabGroup.selectedIndex = 0;
        }
    }
    /**
     * @param {?} stickAtPx
     * @return {?}
     */
    calculateOffset(stickAtPx) {
        this.offset = +stickAtPx + this.TABS_HEIGHT;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setStyledDxcSectionTabbedGroup(input) {
        return css `
     #dxcTabbedSection .mat-tab-group {
        ${input.stickAtPx ? css `
          z-index: 500;
          position: sticky;
          top: ${+input.stickAtPx}px;`
            : css `
          z-index: 10;
          position: initial;
          top: unset;
        `};
      }`;
    }
}
DxcTabbedSectionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-tabbed-section',
                template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\">\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
                styles: [""]
            }] }
];
/** @nocollapse */
DxcTabbedSectionComponent.ctorParameters = () => [];
DxcTabbedSectionComponent.propDecorators = {
    tabsMode: [{ type: Input }],
    tabsTheme: [{ type: Input }],
    disableTabsRipple: [{ type: Input }],
    stickAtPx: [{ type: Input }],
    sections: [{ type: Input }],
    sectionTabGroup: [{ type: ViewChild, args: [DxcTabsComponent, { static: true },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTabbedSectionModule {
}
DxcTabbedSectionModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcTabbedSectionComponent
                ],
                imports: [
                    BrowserModule,
                    ReactiveFormsModule,
                    FormsModule,
                    CommonModule,
                    MatTabsModule,
                    MatIconModule,
                    ScrollSpyModule,
                    DxcTabsModule
                ],
                exports: [
                    DxcTabbedSectionComponent
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-paginator/dxc-paginator.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcPaginatorComponent {
    constructor() {
        this.firstFunction = new EventEmitter();
        this.nextFunction = new EventEmitter();
        this.prevFunction = new EventEmitter();
        this.lastFunction = new EventEmitter();
        this.buttonMargin = { left: 'xxsmall', right: 'xxsmall' };
        this.firstImgSrc = "../../assets/previousPage.svg";
        this.prevImgSrc = "../../assets/previous.svg";
        this.nextImgSrc = "../../assets/next.svg";
        this.lastImgSrc = "../../assets/nextPage.svg";
        this.showFirst = false;
        this.showLast = false;
        this.showNext = false;
        this.showPrev = false;
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.calculateInternalValues(this.defaultInputs.getValue());
        this.setButtonVisibility(this.paginationActions);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.calculateInternalValues(this.defaultInputs.getValue());
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onFirstHandler($event) {
        this.currentPage = 1;
        this.firstFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onNextHandler($event) {
        this.currentPage = +this.currentPage + 1;
        this.nextFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onPrevHandler($event) {
        this.currentPage = +this.currentPage - 1;
        this.prevFunction.emit(this.currentPage);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onLastHandler($event) {
        this.currentPage = this.totalPages;
        this.lastFunction.emit(this.currentPage);
    }
    /**
     * @private
     * @param {?} paginationActions
     * @return {?}
     */
    setButtonVisibility(paginationActions) {
        if (paginationActions) {
            paginationActions.forEach((/**
             * @param {?} item
             * @return {?}
             */
            item => {
                switch (item) {
                    case 'first':
                        this.showFirst = true;
                        break;
                    case 'next':
                        this.showNext = true;
                        break;
                    case 'prev':
                        this.showPrev = true;
                        break;
                    case 'last':
                        this.showLast = true;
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
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    calculateInternalValues(input) {
        this.totalPages = Math.ceil(input.totalItems / input.itemsPerPage);
        this.currentPageInternal = input.currentPage === -1 ? input.totalPages : input.currentPage;
        this.minItemsPerPage = this.currentPageInternal === 1 ? this.currentPageInternal : (this.currentPageInternal - 1) * input.itemsPerPage + 1;
        this.maxItemsPerPage = this.minItemsPerPage - 1 + input.itemsPerPage > input.totalItems ? input.totalItems : this.minItemsPerPage - 1 + input.itemsPerPage;
    }
}
DxcPaginatorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-paginator',
                template: "<div class=\"paginator-container\">\r\n    <div class=\"labels-container\">\r\n        <span class=\"total-items-container\">\r\n            {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n        </span>\r\n        <dxc-button *ngIf=\"showFirst\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onFirstHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"firstImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showPrev\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onPrevHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"prevImgSrc\"\r\n                [disabled]=\"currentPageInternal === 1\"\r\n        ></dxc-button>\r\n        <span>\r\n                 Page: {{ currentPageInternal }} of {{ totalPages }}\r\n        </span>\r\n        <dxc-button *ngIf=\"showNext\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onNextHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"nextImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n        <dxc-button *ngIf=\"showLast\"\r\n                mode=\"flat\"\r\n                (onClick)=\"onLastHandler($event)\"\r\n                size=\"small\"\r\n                [margin]=\"buttonMargin\"\r\n                [iconSrc]=\"lastImgSrc\"\r\n                [disabled]=\"currentPageInternal === totalPages\"\r\n        ></dxc-button>\r\n    </div>\r\n</div>",
                styles: [".pagination{margin-top:20px;display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center}.paginator-container{display:-webkit-box;display:flex;height:64px;background-color:#d1d9e0!important}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
            }] }
];
/** @nocollapse */
DxcPaginatorComponent.ctorParameters = () => [];
DxcPaginatorComponent.propDecorators = {
    currentPage: [{ type: Input }],
    itemsPerPage: [{ type: Input }],
    totalItems: [{ type: Input }],
    paginationActions: [{ type: Input }],
    firstFunction: [{ type: Output }],
    nextFunction: [{ type: Output }],
    prevFunction: [{ type: Output }],
    lastFunction: [{ type: Output }]
};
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
class DxcPaginatorModule {
}
DxcPaginatorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcPaginatorComponent
                ],
                imports: [
                    CommonModule,
                    DxcButtonModule
                ],
                exports: [
                    DxcPaginatorComponent
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: public-api.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

/**
 * @fileoverview added by tsickle
 * Generated from: diaas-dxc-ngx-cdk.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

export { DXCAlertModule, DXCDialogModule, DXCDropdownModule, DXCFooterModule, DXCHeaderModule, DXCInputTextModule, DXCSelectModule, DXCToggleModule, DXCUploadModule, DxcAccordionComponent, DxcAccordionModule, DxcAlertComponent, DxcBoxComponent, DxcBoxModule, DxcButtonComponent, DxcButtonModule, DxcCardComponent, DxcCardModule, DxcCheckboxComponent, DxcCheckboxModule, DxcDateComponent, DxcDateModule, DxcDialogComponent, DxcDropdownComponent, DxcFooterComponent, DxcHeaderComponent, DxcPaginatorComponent, DxcPaginatorModule, DxcProgressbarComponent, DxcProgressbarModule, DxcRadioComponent, DxcRadioModule, DxcSelectComponent, DxcSliderComponent, DxcSliderModule, DxcSpinnerComponent, DxcSpinnerModule, DxcSwitchComponent, DxcSwitchModule, DxcTabbedSectionComponent, DxcTabbedSectionModule, DxcTableComponent, DxcTableModule, DxcTabsComponent, DxcTabsModule, DxcTagComponent, DxcTagModule, DxcTextInputComponent, DxcToggleComponent, DxcUploadComponent, Formats, MY_FORMATS, ScrollSpyModule, ThemeModule, ThemeService, ScrollSpyDirective as ɵa, THEMES as ɵb, ACTIVE_THEME as ɵc, ThemeDirective as ɵe, CssUtils as ɵf, ThemeModule as ɵg, defaultTheme as ɵh, DXCMaskDirective as ɵi, defaultTheme as ɵj, DxcTabComponent as ɵk, DxcDragAndDropComponent as ɵl, DxcFilePreviewComponent as ɵm, DxcFilesPreviewComponent as ɵn, DxcUploadButtonsComponent as ɵo, DxcFilesToUploadComponent as ɵp, DxcTransactionsComponent as ɵq, DxcTransactionComponent as ɵr };
//# sourceMappingURL=diaas-dxc-ngx-cdk.js.map
