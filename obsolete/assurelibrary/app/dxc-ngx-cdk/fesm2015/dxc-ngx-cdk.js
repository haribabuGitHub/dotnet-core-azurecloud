import { EventEmitter, Directive, ElementRef, Input, Output, NgModule, Injectable, Optional, Inject, Component, HostBinding, ViewChild, ChangeDetectionStrategy, ChangeDetectorRef, HostListener, QueryList, ContentChildren, InjectionToken, TemplateRef, IterableDiffers, ViewContainerRef, ɵɵdefineInjectable, ViewEncapsulation, ContentChild, EmbeddedViewRef, isDevMode, Attribute, ComponentFactoryResolver } from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { Subject, BehaviorSubject, isObservable, of } from 'rxjs';
import { css } from 'emotion';
import { coerceBooleanProperty, coerceNumberProperty, coerceArray } from '@angular/cdk/coercion';
import { MatExpansionModule, MatIconModule, MatSnackBarModule, MatButtonModule, MatCardModule, MatCheckboxModule, MatInputModule, MatTooltipModule, MatFormFieldModule, MatAutocompleteModule, MatDatepickerModule, DateAdapter, MAT_DATE_LOCALE, MAT_DATE_FORMATS, MatMenuModule, MatToolbarModule, MatProgressBarModule, MatRadioModule, MatSelectModule, MatSliderModule, MatProgressSpinnerModule, MatSlideToggleModule, MatTab, MatTabGroup, MatTabsModule, MatButtonToggleModule } from '@angular/material';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, FormControl, FormBuilder, ReactiveFormsModule } from '@angular/forms';
import * as momentImported from 'moment';
import '@angular/material/datepicker';
import { MdePopoverTrigger, MdePopoverModule } from '@material-extended/mde';
import { MAT_MOMENT_DATE_FORMATS, MatMomentDateModule, MomentDateAdapter } from '@angular/material-moment-adapter';
import { ClickOutsideModule } from 'ng-click-outside';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { isArray } from 'util';
import '@angular/material/select';
import { EventEmitter as EventEmitter$1 } from 'events';
import { Directionality } from '@angular/cdk/bidi';
import { isDataSource, DataSource } from '@angular/cdk/collections';
import { takeUntil } from 'rxjs/operators';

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
 * Generated from: lib/theme/theme.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class ThemeService {
    constructor() {
        this.themeChange = new EventEmitter();
    }
    /**
     * @return {?}
     */
    getTheme() {
        return this.theme;
    }
    /**
     * @param {?} propName
     * @return {?}
     */
    getProperty(propName) {
        return this.theme.properties[propName];
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    registerTheme(theme) {
        this.theme = theme;
        this.themeChange.emit(this.theme);
    }
}
ThemeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ThemeService.ctorParameters = () => [];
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
        this.getTheme();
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
    }
    /**
     * @private
     * @return {?}
     */
    getTheme() {
        if (this._themeService !== null && this._themeService !== undefined) {
            /** @type {?} */
            const active = this._themeService.getTheme();
            if (active) {
                this.updateTheme(active);
            }
            this._themeService.themeChange
                .subscribe((/**
             * @param {?} theme
             * @return {?}
             */
            (theme) => {
                this.updateTheme(theme);
            }));
        }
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
    { type: ThemeService, decorators: [{ type: Optional }, { type: Inject, args: ['ThemeService',] }] }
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
        this.onClick = new EventEmitter();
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
    get isExpanded() { return this._isExpanded; }
    /**
     * @param {?} value
     * @return {?}
     */
    set isExpanded(value) {
        this._isExpanded = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedIsExpanded = this.isExpanded || false;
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
        this.renderedIsExpanded = this.isExpanded;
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
            this.onClick.emit(!this.renderedIsExpanded);
            if (this.isExpanded === undefined || this.isExpanded === null) {
                this.renderedIsExpanded = !this.renderedIsExpanded;
            }
        }
        this.renderedIsExpanded === true ? this._matExpansionPanel.open() : this._matExpansionPanel.close();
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
                template: "<mat-accordion [ngClass] = \"[mode === 'alternative' ? 'alternative': 'default']\">\r\n  <mat-expansion-panel #matExpansionPanel [ngClass] = \"[disabled ? 'disabled': '']\" [disabled]=\"disabled\" [expanded]=\"renderedIsExpanded\">\r\n    <mat-expansion-panel-header (click)=\"onClickHandler($event)\" [expandedHeight]=\"'48px'\">\r\n      <mat-panel-title [ngClass]=\"iconPosition === 'after' ? 'after' : 'before'\">\r\n        <span *ngIf=\"label\">{{label}}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\">\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{assistiveText}}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg class=\"up\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\"/><path d=\"M0 0h24v24H0z\" fill=\"none\"/></svg>\r\n        <svg class=\"down\" xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\"><path d=\"M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z\"/><path fill=\"none\" d=\"M0 0h24v24H0V0z\"/></svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block}:host mat-accordion{display:block}:host mat-accordion mat-expansion-panel ::ng-deep{box-shadow:0 6px 10px var(--black,#000) 24}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header{font-size:16px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-expansion-indicator{display:none}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header span.mat-content{align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title{display:flex;align-items:center}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title img{width:20px;height:20px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after{flex-direction:row}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.after img{margin-left:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before{flex-direction:row-reverse;justify-content:flex-end}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-title.before img{margin-right:10px}:host mat-accordion mat-expansion-panel ::ng-deep mat-expansion-panel-header mat-panel-description{font-size:14px;font-style:italic;justify-content:flex-end;margin-right:30px}", ":host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.light mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.light mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:.65;cursor:not-allowed}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:block;fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:none}:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--darkGrey,#666)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{fill:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.light mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);opacity:.8;cursor:not-allowed}:host.light mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 30px}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--white,#fff);opacity:.5;display:block}:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.light mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}", ":host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{max-height:64px;padding:8px 30px}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--darkGrey,#666)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:1px solid var(--lightGrey,#d9d9d9);border-bottom-left-radius:0;border-bottom-right-radius:0}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.down{display:none}:host.dark mat-accordion mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--black,#000)}:host.dark mat-accordion mat-expansion-panel.disabled{background-color:var(--white,#fff);opacity:1;cursor:not-allowed}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:8px 30px}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled){background-color:var(--black,#000);border:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover{background-color:var(--lightBlack,#212121)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header:hover .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header svg.down{fill:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--lightGrey,#d9d9d9)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded{border-bottom:2px solid var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-indicator::after,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded .mat-expansion-panel-header-title{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep mat-expansion-panel-header.mat-expanded svg.up{display:block;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel:not(.disabled) ::ng-deep div.mat-expansion-panel-content div.mat-expansion-panel-body{color:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled{background-color:var(--black,#000);border:2px solid var(--lightGrey,#d9d9d9);opacity:.65;cursor:not-allowed}:host.dark mat-accordion.alternative mat-expansion-panel.disabled mat-expansion-panel-header{max-height:64px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header{padding:6px 28px}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.up{display:none}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header svg.down{display:block;opacity:.5;fill:var(--white,#fff)}:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-description,:host.dark mat-accordion.alternative mat-expansion-panel.disabled ::ng-deep mat-expansion-panel-header .mat-expansion-panel-header-title{color:var(--white,#fff);opacity:.5}"]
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
    onClick: [{ type: Output }],
    theme: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    isExpanded: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ['class.light',] }],
    isDark: [{ type: HostBinding, args: ['class.dark',] }],
    _matExpansionPanel: [{ type: ViewChild, args: ['matExpansionPanel', { static: true },] }]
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
                imports: [
                    CommonModule,
                    MatExpansionModule,
                    MatIconModule,
                    BrowserAnimationsModule
                ],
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
                template: "<div class=\"alert\" [ngClass]=\"{ modal: mode == 'modal' }\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    (click)=\"onCloseHandler($event)\"\r\n    [ngClass]=\"{ backVisible: mode == 'modal' }\"\r\n    *ngIf=\"mode == 'modal'\"\r\n  ></div>\r\n  <div\r\n    class=\"container\"\r\n    [ngClass]=\"{\r\n      infoHeader: type == 'info',\r\n      warningHeader: type == 'warning',\r\n      errorHeader: type == 'error',\r\n      confirmHeader: type == 'confirm'\r\n    }\"\r\n  >\r\n    <div class=\"alertHeader\">\r\n      <div *ngIf=\"type == 'info'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#4A90E2\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          INFORMATION\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'warning'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#FFD806\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path d=\"M1 21h22L12 2 1 21zm12-3h-2v-2h2v2zm0-4h-2v-4h2v4z\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          WARNING\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'error'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#EE2222\"\r\n          >\r\n            <path\r\n              d=\"M12 2C6.47 2 2 6.47 2 12s4.47 10 10 10 10-4.47 10-10S17.53 2 12 2zm5 13.59L15.59 17 12 13.41 8.41 17 7 15.59 10.59 12 7 8.41 8.41 7 12 10.59 15.59 7 17 8.41 13.41 12 17 15.59z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          ERROR\r\n        </span>\r\n      </div>\r\n      <div *ngIf=\"type == 'confirm'\" class=\"headerLabel\">\r\n        <div class=\"icon\">\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n            fill=\"#7ED321\"\r\n          >\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n            <path\r\n              d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"mainLabel\">\r\n          SUCCESS\r\n        </span>\r\n      </div>\r\n      <span *ngIf=\"inlineText\" class=\"spacer\"> - </span>\r\n      <div class=\"inlineContainer\">\r\n        <span *ngIf=\"inlineText\" class=\"inlineText\"> {{ inlineText }} </span>\r\n        <span\r\n          class=\"closeIcon\"\r\n          *ngIf=\"isCloseVisible || mode == 'modal'\"\r\n          (click)=\"onCloseHandler($event)\"\r\n          data-testId=\"closeIcon\"\r\n        >\r\n          <svg\r\n            xmlns=\"http://www.w3.org/2000/svg\"\r\n            width=\"24\"\r\n            height=\"24\"\r\n            viewBox=\"0 0 24 24\"\r\n          >\r\n            <path\r\n              d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n            />\r\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          </svg>\r\n        </span>\r\n      </div>\r\n    </div>\r\n    <div #contents class=\"contentContainer\">\r\n      <ng-content></ng-content>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host .alert{display:flex}:host .alert.modal{width:100%;height:100%;justify-content:center;align-items:center;top:0;left:0;position:fixed;z-index:312}:host .alert.modal .container{max-height:50vh;height:auto}:host .alert.modal .container .contentContainer.content{display:block;font:14px Open Sans;padding:4px 53px 20px;overflow:auto;height:calc(100% - 48px - 24px)}:host .alert.modal .container .contentContainer.content ::ng-deep span{display:block}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:transparent;transition:opacity 225ms cubic-bezier(.4,0,.2,1)}:host .backVisible{background-color:rgba(0,0,0,.7)}:host .container{outline:0;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);box-shadow:rgba(0,0,0,.2) 0 1px 3px;border-radius:4px;z-index:1}:host .container .alertHeader{max-height:100%;position:relative;color:rgba(0,0,0,.87);transition:box-shadow .3s cubic-bezier(.4,0,.2,1);display:flex;align-items:center}:host .container .alertHeader .inlineContainer{padding-right:12px;display:flex;flex-grow:1;overflow:hidden;align-items:center}:host .container .alertHeader .headerLabel{display:flex;align-items:center}:host .container .alertHeader .headerLabel .icon{padding:12px;display:inline-flex;border-top-left-radius:4px;border-bottom-left-radius:4px}:host .container .alertHeader .headerLabel .mainLabel{padding:0 10px 0 0;font-weight:700}:host .container .alertHeader .closeIcon{display:flex;justify-content:flex-end}:host .container .alertHeader .closeIcon svg{cursor:pointer;width:20px;height:20px}:host .container .alertHeader .spacer{font:bolder 12px Open Sans;margin-right:10px}:host .container .alertHeader .inlineText{font:12px Open Sans;text-overflow:ellipsis;white-space:nowrap;overflow:hidden}:host .container .contentContainer:not(.content){display:none}:host .container .content{display:block;font:14px Open Sans;padding:4px 53px 20px}:host .infoHeader{background-color:var(--lightBlue,#cee0f5)}:host .warningHeader{background-color:var(--lightYellow,#fcf2bd)}:host .errorHeader{background-color:var(--lightPink,#f9cfcf)}:host .confirmHeader{background-color:var(--lightGreen,#dbf1c4)}"]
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
 * Generated from: lib/dxc-alert/dxc-alert.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DXCAlertModule {
}
DXCAlertModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcAlertComponent],
                imports: [CommonModule, MatSnackBarModule],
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
                template: "<button type=\"button\"\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                providers: [CssUtils],
                styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black,#000)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow,#ffed00)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black,#000);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow,#ffed00)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack,#212121);color:var(--yellow,#ffed00)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white,#fff);background:0 0;border-color:var(--white,#fff);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow,#ffed00)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white,#fff)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey,#d9d9d9);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey,#d9d9d9)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey,#666)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}"]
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
                    MatIconModule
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
          background-color: var(--black, black);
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
          background-color: var(--lightBlack, #212121);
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
          background-color: var(--white, white);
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
        border-color: var(--yellow, #FFED00);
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
                imports: [
                    CommonModule,
                    MatCardModule,
                ],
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
            size: "fitContent"
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.onChange = new EventEmitter();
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
        this.renderedChecked = this.checked;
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
        this.renderedChecked = this.checked;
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
     * @param {?} $event
     * @return {?}
     */
    onValueChange($event) {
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
      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,
      .mat-checkbox-checked.mat-accent .mat-checkbox-background{
          background: var(--yellow) !important;
      }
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
                template: "<mat-checkbox\r\n  theme\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  [aria-labelledby]=\"arialabelledby\"\r\n  (change)=\"onValueChange($event)\"\r\n  data-testid=\"dxcCheckbox\"\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                providers: [CssUtils],
                styles: ["", ":host.light{display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black,#000)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed,#d0011b);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white,#fff)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey,#666);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed,#ff6161);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey,#666)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white,#fff);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey,#666)!important}"]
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
    arialabelledby: [{ type: Input }],
    onChange: [{ type: Output }],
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
                    FormsModule,
                    MatCheckboxModule,
                    ThemeModule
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
class DxcDateComponent {
    /**
     * @param {?} utils
     * @param {?} elem
     */
    constructor(utils, elem) {
        this.utils = utils;
        this.format = 'dd-MM-yyyy';
        this.theme = 'light';
        this.onInputChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.defaultInputs = new BehaviorSubject({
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
    calculateComponentValues() {
        this.size = this.size ? this._sizes.find((/**
         * @param {?} item
         * @return {?}
         */
        item => item === this.size)) : 'medium';
        this.popOverOffsetX = this.size === 'fillParent' ? null : '130';
        this.isDisabled = this.disabled;
        this.format = this.format ? this.format : this.defaultInputs.getValue().format;
        this.renderedValue = this.value;
        this.dateValue = this.getMomentValue(this.renderedValue, this.format);
        // this.calendarIconSrc =  this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
        this.calendarIconSrc = this.theme === 'light' ? "assets/calendar.svg" : "../../assets/calendar_dark.svg";
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.calculateComponentValues();
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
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
        this.calculateComponentValues();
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
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onInputChangeHandler(value) {
        if (this._isCalendarOpened)
            this.closeCalendar();
        /** @type {?} */
        let _dateValue = this.getMomentValue(value, this.format);
        /** @type {?} */
        let _dateReturn = {
            stringValue: value,
            dateValue: _dateValue.isValid() ? _dateValue.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.renderedValue = value;
            this.dateValue = _dateValue;
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onSelectedChangeHandler(value) {
        /** @type {?} */
        let _stringValue = this.getDateStringValue(value, this.format);
        /** @type {?} */
        let _dateReturn = {
            stringValue: _stringValue,
            dateValue: value.isValid() ? value.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.dateValue = value;
            this.renderedValue = _stringValue;
        }
        this.closeCalendar();
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onBlurHandler(value) {
        this.onBlur.emit(value);
    }
    /**
     * @return {?}
     */
    onClickOutsideHandler() {
        if (this._isCalendarOpened) {
            if (!this._isOpenClicked && !this._isSelectingDate) {
                this.closeCalendar();
            }
            else {
                this._isOpenClicked = false;
                this._isSelectingDate = false;
            }
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    openCalendar(event) {
        this._dxcCalendar.activeDate = this.dateValue.isValid() ? this.dateValue : moment();
        this._dxcCalendar.currentView = 'month';
        this._dxcTrigger.openPopover();
        this.resetCalendarState(true);
        setTimeout((/**
         * @return {?}
         */
        () => {
            this._calendarElemRef['_moveFocusOnNextTick'] = true;
        }), 100);
    }
    /**
     * @return {?}
     */
    closeCalendar() {
        this._dxcTrigger.closePopover();
        this.resetCalendarState();
    }
    /**
     * @return {?}
     */
    onSelectingDateHandler() {
        this._isSelectingDate = true;
    }
    /**
     * @private
     * @param {?=} value
     * @return {?}
     */
    resetCalendarState(value = false) {
        this._isOpenClicked = this._isCalendarOpened = this._isSelectingDate = value;
    }
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    getMomentValue(value, format) {
        return moment(value, format.toUpperCase(), true);
    }
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    getDateStringValue(value, format) {
        return value.format(format.toUpperCase());
    }
    /**
     * @return {?}
     */
    getCalendarContentStyle() {
        return css `
      width: 297px;
      background: white;

      .mat-calendar {
        width: 100%;
      }
      .mat-calendar-content {
        height: 88%;
      }
      .mat-calendar-table {
        height: 100%;
      }
      .mat-calendar-header {
        color: black;
        padding: 0px;
        margin-bottom: 5px;
        .mat-calendar-controls {
          margin: 0px;
        }
        .mat-calendar-arrow {
          margin-left: 8px;
        }
      }
      .mat-calendar-table-header th {
        font-size: 12px;
      }

      .mat-calendar-period-button {
        font-size: 16px;
      }
      .mat-calendar-body-selected {
        border-color: var(--black, black);
        background-color: var(--black, black);
        color: var(--yellow, yellow);
        &:hover {
          background-color: var(--black, black)
        }
        &.mat-calendar-body-today {
          border: none;
          box-shadow: none;
        }
      }
      mat-month-view .mat-calendar-body-cell-content {
        width: 28px;
        height: 28px;
      }
      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {
        &:not(.mat-calendar-body-selected):hover {
          background-color: var(--lightGrey, #D9D9D9) !important;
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
     `;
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
    `;
    }
}
DxcDateComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-date",
                template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n\t[arialabelledby]=\"arialabelledby\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\"\r\n  [mdeFocusTrapAutoCaptureEnabled]=\"true\" [mdeFocusTrapEnabled]=\"true\"\r\n  [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\" tabindex=\"0\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar tabindex=\"0\"\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n\t\t  <mat-calendar-header>\r\n\t\t\t  <button>TODAY</button>\r\n\t\t\t</mat-calendar-header>\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
            }] }
];
/** @nocollapse */
DxcDateComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ElementRef }
];
DxcDateComponent.propDecorators = {
    value: [{ type: Input }],
    format: [{ type: Input }],
    label: [{ type: Input }],
    theme: [{ type: Input }],
    iconSrc: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    assistiveText: [{ type: Input }],
    invalid: [{ type: Input }],
    disableRipple: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    onInputChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    _dxcTrigger: [{ type: ViewChild, args: [MdePopoverTrigger, { static: false },] }],
    _dxcCalendar: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }],
    _calendarElemRef: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcTextInputComponent {
    /**
     * @param {?} fb
     * @param {?} utils
     * @param {?} ref
     */
    constructor(fb, utils, ref) {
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
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.loading = new BehaviorSubject(false);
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
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.renderedValue = this.value;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.bindAutocompleteOptions();
        this.autocompleteFunction("");
        this.formControl = new FormControl({ value: this.value, disabled: this.disabled });
        // this.form = this.fb.group({
        //   formControl: new FormControl({ value: '', disabled: this.disabled })
        // });
    }
    /**
     * @private
     * @return {?}
     */
    bindAutocompleteOptions() {
        if (this.autocompleteOptions && Array.isArray(this.autocompleteOptions)) {
            this.options = this.autocompleteOptions;
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.setCursorSelection(this.singleInput);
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
        this._valueChangeTrack = true;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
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
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickOption($event) {
        this.onChange.emit($event);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event;
        }
        else {
            this.singleInput.nativeElement.value = this.renderedValue;
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    autocompleteFunction(value) {
        if (value &&
            value !== undefined &&
            this.autocompleteOptions &&
            Array.isArray(this.autocompleteOptions)) {
            /** @type {?} */
            const inputValue = value.toLowerCase();
            this.options = this.autocompleteOptions.filter((/**
             * @param {?} option
             * @return {?}
             */
            option => option.toLowerCase().includes(inputValue)));
        }
        else if (this.autocompleteOptions &&
            typeof this.autocompleteOptions === "function") {
            this.loading.next(true);
            this.autocompleteOptions(value).subscribe((/**
             * @param {?} autocompleteOptionsList
             * @return {?}
             */
            autocompleteOptionsList => {
                this.options = autocompleteOptionsList;
                this.ref.markForCheck();
                this.loading.next(false);
            }), (/**
             * @param {?} err
             * @return {?}
             */
            err => (this.options = ["Error"])));
        }
    }
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.onBlur.emit(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    setCursorSelection(input) {
        if (!this.clicked && input && this.type !== 'number') {
            input.nativeElement.selectionStart = this.selectionStart;
            input.nativeElement.selectionEnd = this.selectionEnd;
        }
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
    /**
     * @return {?}
     */
    getAutoCompleteStyle() {
        return css `
      &::-webkit-scrollbar {
        width: 3px;
      }
      &::-webkit-scrollbar-track {
        background-color: var(--lightGrey, #d9d9d9);
        border-radius: 3px;
      }
      &::-webkit-scrollbar-thumb {
        background-color: var(--darkGrey, #666666);
        border-radius: 3px;
      }
    `;
    }
}
DxcTextInputComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-text",
                template: "<mat-form-field [class.invalid]=\"invalid\" [class.disabled]=\"disabled\" appearance=\"standard\"><span matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span><img matPrefix (click)=\"onClickPrefixHandler($event)\" [attr.aria-labelledby]=\"arialabelledby\" class=\"prefixElement\" *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\" />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input matInput #dxcSingleInput [value]=\"renderedValue\" *ngIf=\"type === 'number'\" (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\" (click)=\"onClickHandle($event)\" [required]=\"required\" [name]=\"name\" type=\"text\"\r\n    [errorStateMatcher]=\"matcher\" [placeholder]=\"placeholder\" [disabled]=\"disabled\" [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\"\r\n    [matTooltip]=\"toolTip\" step=\"any\" [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\"\r\n    [attr.maxLength]=\"maxLength\" [attr.allowdecimalvalue]=\"allowDecimalValue\" numbersOnly />\r\n  <input matInput #dxcSingleInput [value]=\"renderedValue\" *ngIf=\"type !== 'number'\" (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\" (click)=\"onClickHandle($event)\" [required]=\"required\" [name]=\"name\" [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\" [placeholder]=\"placeholder\" [disabled]=\"disabled\" [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\"\r\n    [matTooltip]=\"toolTip\" step=\"any\" [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\"\r\n    [attr.maxLength]=\"maxLength\" />\r\n  <!-- <span matSuffix tabindex=\"0\" [attr.aria-label]=\"label\"\r\n  (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffix &&\r\n    !suffixIconSrc\">{{ suffix }}</span>\r\n  <img matSuffix tabindex=\"0\" [attr.aria-label]=\"label\" (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\" src=\"{{ suffixIconSrc }}\" /> -->\r\n  <a href=\"javascript:void(0)\" matSuffix tabindex=\"0\" (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\" *ngIf=\"suffix && !suffixIconSrc\"><span>{{ suffix }}</span></a>\r\n    <a\r\n    href=\"javascript:void(0)\" matSuffix tabindex=\"0\" [attr.aria-labelledby]=\"arialabelledby\" class=\"suffixElement\"\r\n    (click)=\"onClickSuffixHandler($event)\" *ngIf=\"suffixIconSrc\"><img src=\"{{ suffixIconSrc }}\" /></a>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option (click)=\"onClickOption(option)\" *ngFor=\"let option of options\" [value]=\"option\">{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                providers: [CssUtils],
                styles: [":host.dxc-light .mat-form-field.disabled{pointer-events:none}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-hint{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep.mat-focused .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black,#000)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}"]
            }] }
];
/** @nocollapse */
DxcTextInputComponent.ctorParameters = () => [
    { type: FormBuilder },
    { type: CssUtils },
    { type: ChangeDetectorRef }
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
    type: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    autocompleteOptions: [{ type: Input }],
    max: [{ type: Input }],
    maxLength: [{ type: Input }],
    minLength: [{ type: Input }],
    min: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    toolTip: [{ type: Input, args: ['tooltip',] }],
    toolTipPosition: [{ type: Input, args: ['tooltipposition',] }],
    arialabelledby: [{ type: Input }],
    allowDecimalValue: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ["dxcSingleInput", { static: false },] }]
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
class InvalidStateMatcher {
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
 * Generated from: lib/dxc-text-input/number-only.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class NumberDirective {
    /**
     * @param {?} _el
     */
    constructor(_el) {
        this._el = _el;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onInputChange(event) {
        /** @type {?} */
        const initalValue = this._el.nativeElement.value;
        /** @type {?} */
        let isAllowDecimal = this._el.nativeElement.getAttribute('allowdecimalvalue');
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
    }
}
NumberDirective.decorators = [
    { type: Directive, args: [{
                selector: 'input[numbersOnly]'
            },] }
];
/** @nocollapse */
NumberDirective.ctorParameters = () => [
    { type: ElementRef }
];
NumberDirective.propDecorators = {
    onInputChange: [{ type: HostListener, args: ['input', ['$event'],] }]
};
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
class DXCInputTextModule {
}
DXCInputTextModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcTextInputComponent,
                    NumberDirective
                ],
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    MatInputModule,
                    MatTooltipModule,
                    MatFormFieldModule,
                    FormsModule,
                    MatAutocompleteModule
                ],
                exports: [DxcTextInputComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
const ɵ0 = MAT_MOMENT_DATE_FORMATS;
class DxcDateModule {
}
DxcDateModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcDateComponent
                ],
                imports: [
                    CommonModule,
                    MatDatepickerModule,
                    MatMomentDateModule,
                    FormsModule,
                    DXCInputTextModule,
                    DxcBoxModule,
                    ThemeModule,
                    MdePopoverModule,
                    ClickOutsideModule
                ],
                providers: [
                    { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
                    { provide: MAT_DATE_FORMATS, useValue: ɵ0 }
                ],
                exports: [
                    DxcDateComponent
                ]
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
        this.overlay = true;
        this.isCloseVisible = true;
        this.closeTitle = 'Close';
        this.minimizeTitle = 'Minimize';
        this.maximizeTitle = 'Maximize';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
        this.isMinimize = false;
        this.cdkDragDisabled = false;
        this.defaultInputs = new BehaviorSubject({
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
        (event) => {
            /** @type {?} */
            const element = event.source.getRootElement();
            /** @type {?} */
            const coordinate = element.getBoundingClientRect();
            /** @type {?} */
            const inputs = { dragtop: (300 + (coordinate.y)) + 'px', dragleft: (110 + (coordinate.x) + 'px') };
            this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
            this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        });
    }
    ;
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
    onMinimizeHandler($event) {
        this.isMinimize = true;
        this.cdkDragDisabled = true;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onMaxmimizeHandler($event) {
        this.isMinimize = false;
        this.cdkDragDisabled = false;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onBackgroundClickHandler($event) {
        this.onBackgroundClick.emit($event);
    }
    /**
     * @private
     * @param {?} overlay
     * @return {?}
     */
    overlayStyle(overlay) {
        if (overlay === true) {
            return css `
        background-color: rgba(0, 0, 0, 0.7);
      `;
        }
        else
            return css `
        background-color: transparent;
      `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
    .minimizedialog{
      position: absolute !important;
      left: calc(100vw - ${inputs.dragleft});
      top: calc(100vh - ${inputs.dragtop});
      width: 12% !important;
      z-index: 99999;
    }
    .dialog {
        position: fixed;
        z-index: 200;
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
          ${this.overlayStyle(inputs.overlay)}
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
            background-color: var(--white, white);
            .closeIcon {
              display: flex;
              justify-content: flex-end;
              position: absolute;
              top: 4px;
              right: 7px;
              svg {
                cursor: pointer;
                width: 34px;
                height: 34px;
              }
            }
            .miniIcon {
              display: flex;
              justify-content: flex-end;
              position: absolute;
              top: 4px;
              right: 32px;
              svg {
                cursor: pointer;
                width: 34px;
                height: 34px;
              }
            }
            .maxIcon {
              display: flex;
              justify-content: flex-end;
              position: absolute;
              top: 6px;
              right: 6px;
              svg {
                cursor: pointer;
                width: 28px;
                height: 26px;
              }
            }
            .content {
              overflow-y: auto;
              &::-webkit-scrollbar {
                width: 3px;
              }
              &::-webkit-scrollbar-track {
                background-color: var(--lightGrey, #D9D9D9);
                border-radius: 3px;
              }
              &::-webkit-scrollbar-thumb {
                background-color: var(--darkGrey, #666666);
                border-radius: 3px;
              }
              ::-webkit-scrollbar {
                width: 3px;
              }
              ::-webkit-scrollbar-track {
                background-color: var(--lightGrey, #D9D9D9);
                border-radius: 3px;
              }
              ::-webkit-scrollbar-thumb {
                background-color: var(--darkGrey, #666666);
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
                template: "<div class=\"dialog\">\r\n  <div class=\"backOverlay\" role=\"overlay\" (click)=\"onBackgroundClickHandler($event)\" [class.backVisible]=\"overlay\">\r\n  </div>\r\n  <div class=\"container\" mat-dialog-title>\r\n    <div class=\"dialogContainer\">\r\n      <span *ngIf=\"false\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"minimizeTitle\" class=\"miniIcon\"\r\n        [matTooltip]=\"minimizeTitle\" (click)=\"onMinimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0V0z\" fill=\"none\" />\r\n          <path d=\"M6 19h12v2H6z\" /></svg>\r\n      </span>\r\n      <span *ngIf=\"false\" role=\"link\" tabindex=\"0\" [attr.aria-label]=\"maximizeTitle\" class=\"maxIcon\"\r\n        [matTooltip]=\"maximizeTitle\" (click)=\"onMaxmimizeHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"black\" width=\"18px\" height=\"18px\">\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n          <path\r\n            d=\"M19 19H5V5h7V3H5c-1.11 0-2 .9-2 2v14c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2v-7h-2v7zM14 3v2h3.59l-9.83 9.83 1.41 1.41L19 6.41V10h2V3h-7z\" />\r\n          </svg>\r\n      </span>\r\n      <span role=\"link\" tabindex=\"0\" [attr.aria-label]=\"closeTitle\" class=\"closeIcon\" [matTooltip]=\"closeTitle\"\r\n        *ngIf=\"isCloseVisible\" (click)=\"onCloseHandler($event)\">\r\n        <svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\">\r\n          <path\r\n            d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\" />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n\r\n      <div class=\"content\" [hidden]=\"isMinimize\">\r\n        <ng-content></ng-content>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n",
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
    closeTitle: [{ type: Input }],
    minimizeTitle: [{ type: Input }],
    maximizeTitle: [{ type: Input }],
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
                    MatTooltipModule,
                    DragDropModule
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
        this.onSelectOption = new EventEmitter();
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
        return css `
      margin-top: ${mode === "outlined" ? "-2px" : "2px"};
      .mat-menu-item {
        color: ${color};
        background-color: ${backgroundColor};
        border-color: ${borderColor};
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
          background: var(--darkWhite, #EEEEEE);
        }
        &:active {
          color: white;
          background: var(--darkGrey, #666666);
        }
      }
    `;
    }
    /**
     * @return {?}
     */
    getStylesForLightTheme() {
        return css `
      border-bottom-left-radius: 2px;
      border-bottom-right-radius: 2px;
      border-top-left-radius: 0px;
      border-top-right-radius: 0px;
      max-width: ${this.width}px;
      border: ${this.mode === 'outlined' ? '2px solid' : 'none'};
      ${this.getBackgroundColorBaseOnModeAndTheme("light", this.mode)}
      .mat-menu-item {
        &:hover {
          background: var(--darkWhite, #EEEEEE);
          color: var(--black, black);
        }
        &:active {
          background: var(--lightGrey, #D9D9D9);
        }
      }
      &.basic {
        background-color: var(--black, black);
        .mat-menu-content {
          .mat-menu-item {
            color: var(--white, white);
            &:hover {
              background: var(--darkWhite, #EEEEEE);
              color: var(--black, black);
            }
            &:active {
              background: var(--lightGrey, #D9D9D9);
              color: var(--black, black);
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
        padding-top: 0px !important;
        padding-bottom: 0px !important;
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
        padding-top: 0px !important;
        padding-bottom: 0px !important;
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
        this.onSelectOption.emit(option.value);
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
        align-items: center;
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
                template: "<button\r\n  #dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\">\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \">\r\n\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\">\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:flex;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;flex-direction:row-reverse;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white,#fff) 0 0 no-repeat padding-box;border:2px solid var(--black,#000)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite,#eee)}:host.dxc-light .menu-buttom-label{color:var(--black,#000)}:host.dxc-light .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black,#000)}:host.dxc-light button.mat-button.basic{background-color:var(--black,#000);color:var(--white,#fff);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white,#fff)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite,#eee);color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey,#d9d9d9);color:var(--black,#000)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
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
    onSelectOption: [{ type: Output }],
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
                imports: [
                    CommonModule,
                    MatMenuModule,
                    MatButtonModule
                ],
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
    color: var(--white, white);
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
      background-color: var(--black, black);
      ${this.utils.getTopMargin(input.margin)}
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
        color: var(--white, white);
        font-size: 12px;
        max-width: ${responsive ? "100%" : "40%"};
        width: ${responsive ? "100%" : "40%"};
        text-align: ${responsive ? "center" : "right"};
      }

      .bottomLinksStyle {
        padding-top: 6px;
        border-top: 2px solid var(--yellow, #FFED00);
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
          color: var(--white, white);
          font-size: 12px;
        }
      }
    `;
    }
}
DxcFooterComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-footer",
                template: "<div [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                providers: [CssUtils],
                styles: [".defaultImgLogo{content:url(../../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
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
                imports: [CommonModule, MatToolbarModule],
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
          background: var(--black, black);
          color: var(--white, white);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--white, white);
            color: var(--black, black);
          }
          border-bottom: 2px solid var(--black, black);
        }
      `;
        }
        else {
            return css `
        .mat-toolbar-row {
          background: var(--white, white);
          color: var(--black, black);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--black, black);
            color: var(--white, white);
          }
          border-bottom: 2px solid var(--white, white);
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
            ? "var(--lightGrey, #D9D9D9)"
            : "var(--darkGrey, #666666)"};
          }
          .hamburgerIcon {
            width: 24px;
            height: 24px;
            svg path {
              fill: ${(inputs.theme === "light" && inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--black, black)"
            : "var(--white, white)"};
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
      background-color: var(--lightGrey, #D9D9D9);
      position: fixed;
      top: 0;
      right: 0;
      z-index: 1000;

      color: var(--black, black);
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
                template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\">\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n",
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
                    MatToolbarModule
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
      div#divTable{
        ${this.utils.getMargins(inputs.margin)}
      }  

      table {
        border-collapse: collapse;
        width: 100%;
      
        & tr {
          border-bottom: 1px solid var(--lightGrey, #D9D9D9);
        }

        & td {
          color: var(--darkGrey, #666666);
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
          background-color: var(--black, black);
          color: var(--white, white);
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
                template: "<div id=\"divTable\">\r\n    <table>\r\n        <ng-content></ng-content>\r\n    </table>\r\n</div>",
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
                    MatIconModule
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
        this.styledLink = css `
    text-decoration: none;
  `;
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
                    DxcBoxModule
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
                template: "<div class=\"progressContainer\" [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;justify-content:center;align-items:center;top:0;left:0;flex-direction:column;position:fixed;z-index:3120;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow,#ffed00)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:inline-flex;justify-content:flex-end;width:5%}", ":host.light{color:var(--white,#fff)}:host.light .notOverlayed{color:var(--black,#000)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white,#fff)}:host.dark .notOverlayed{color:var(--white,#fff)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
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
                imports: [CommonModule, MatProgressBarModule],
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
        this.onChange = new EventEmitter();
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
        this.renderedChecked = this.checked;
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
        this.renderedChecked = this.checked;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onValueChange($event) {
        this.onChange.emit($event.source.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.source.checked;
        }
        else {
            $event.source.checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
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
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.utils = null;
    }
}
DxcRadioComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-radio",
                template: "<mat-radio-button\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onValueChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"renderedChecked\"\r\n  [value]=\"value\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                providers: [CssUtils],
                styles: [":host.light{display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed,#d0011b)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:inline-flex;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey,#666)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed,#ff6161)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black,#000)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow,#ffed00);background-color:var(--yellow,#ffed00)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey,#666)}"]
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
    margin: [{ type: Input }],
    size: [{ type: Input }],
    value: [{ type: Input }],
    onChange: [{ type: Output }],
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
                    CommonModule,
                    FormsModule,
                    MatRadioModule,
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
        this.size = "fillParent";
        this.disableOptionCentering = true;
        this.onChange = new EventEmitter();
        this.iconsToShow = []; //Auxiliar property used to get iconName for several values
        //Auxiliar property used to get iconName for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        //The value is not the correct valur to display. Use label instead
        this.showIcon = false;
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.renderedValue = this.value;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.renderedValue) {
            this.getIconAndLabelByValue(this.renderedValue);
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
        this.renderedValue = this.value;
        if (this._dxcSelect)
            this._dxcSelect.writeValue(this.renderedValue);
        this.getIconAndLabelByValue(this.renderedValue);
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
            option => option.iconName && !option.label));
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    getIconAndLabelByValue(value) {
        this.showIcon = false;
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        const multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        value => {
            if (this.options.filter((/**
             * @param {?} selVal
             * @return {?}
             */
            selVal => selVal.value == value))[0]) {
                if (this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].iconName) {
                    this.showIcon = true;
                }
                else {
                    this.showIcon = false;
                }
                this.iconsToShow.push(this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].iconName);
                this.labeltoShow.push(this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].label);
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
                template: "<mat-form-field>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select [id]=\"name\" role=\"listbox\" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n    [disabled]=\"disabled\" [multiple]=\"multiple\" [disableOptionCentering]=\"disableOptionCentering\" [value]=\"renderedValue\" [aria-labelledby]=\"arialabelledby\">\r\n     <mat-select-trigger>\r\n   <mat-icon *ngIf=\"showIcon\"  class=\"mat-icon material-icons icon-color\">{{iconsToShow}}</mat-icon>\r\n     <span>{{ labeltoShow }}</span>\r\n     </mat-select-trigger>\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <mat-icon *ngIf=\"option.iconName\"  class=\"mat-icon material-icons icon-color\">{{option.iconName }}</mat-icon>\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field>",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:flex;flex-grow:unset;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite,#eee)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow,#ffed00)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black,#000);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey,#d9d9d9)}:host mat-select-trigger{display:flex}:host mat-select-trigger div{display:flex}:host mat-select-trigger div.icon-after{justify-content:flex-end;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey,#d9d9d9)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{flex-direction:row-reverse;justify-content:flex-end;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}::ng-deep .cdk-overlay-pane{transform:translateX(0)!important}.icon-color{font-size:17px;color:#6f2c91!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black,#000)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey,#666)}"]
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
    arialabelledby: [{ type: Input }],
    disableOptionCentering: [{ type: Input }],
    onChange: [{ type: Output }],
    _dxcSelect: [{ type: ViewChild, args: ['dxcSelect', { static: false },] }]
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
                    MatIconModule,
                    MatFormFieldModule,
                    ThemeModule,
                    FormsModule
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
        this._showLimitsValues = false;
        this._showInput = false;
        this.theme = "light";
        this.onDragEnd = new EventEmitter();
        this.onChange = new EventEmitter();
        this.inputMargin = { left: 'medium', top: 'xxsmall' };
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
    get showLimitsValues() { return this._showLimitsValues; }
    /**
     * @param {?} value
     * @return {?}
     */
    set showLimitsValues(value) {
        this._showLimitsValues = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    get showInput() { return this._showInput; }
    /**
     * @param {?} value
     * @return {?}
     */
    set showInput(value) {
        this._showInput = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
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
        this.renderedValue = this.value;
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
        this.updateStyles(this.defaultInputs.getValue());
    }
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    updateStyles(inputs) {
        this.className = `${this.getDynamicStyle(inputs)}`;
        this.minValueClass = `${this.getMinLabelContainerClass()}`;
        this.maxValueClass = `${this.getMaxLabelContainerClass(inputs)}`;
    }
    /**
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let newValue = ($event.target ? $event.target.value : $event.value) * 1;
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
    }
    /**
     * controlled dxc-input behaviour
     *
     * @param {?} $event
     * @return {?}
     */
    inputValueChanged($event) {
        /** @type {?} */
        let newValue = $event * 1;
        newValue = (newValue < this.minValue ? this.minValue : newValue);
        newValue = (newValue > this.maxValue ? this.maxValue : newValue);
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
    }
    /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    mouseUp($event) {
        this.onDragEnd.emit(this.renderedValue);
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
          background-color: var(--lightGrey, #D9D9D9);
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

    `;
    }
    /**
     * @return {?}
     */
    getMinLabelContainerClass() {
        return css `    
      font-size: 16px;
      margin-right: 15px;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getMaxLabelContainerClass(inputs) {
        return css `    
      font-size: 16px;
      margin-left: ${inputs.step === 1 ? "15px" : "20px"};
    `;
    }
}
DxcSliderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-slider",
                template: "<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"minValueClass\"> {{ minValue }}</span>\r\n<mat-slider\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value]=\"renderedValue\"\r\n  [tickInterval]=\"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"maxValueClass\"> {{ maxValue }}</span>\r\n<dxc-input-text *ngIf=\"showInput\"\r\n  [value]=\"renderedValue\"\r\n  [name]=\"name\"\r\n  [theme]=\"theme\"\r\n  [disabled]=\"disabled\"\r\n  (onChange)=\"inputValueChanged($event)\"\r\n  [size]=\"'small'\"\r\n  [margin]=\"inputMargin\"\r\n></dxc-input-text>\r\n\r\n\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey,#666)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{transform:scale(.7)!important;border-color:var(--lightGrey,#d9d9d9)!important;background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white,#fff)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey,#d9d9d9);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey,#666);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{transform:scale(1.4);opacity:.3;background-color:var(--white,#fff)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow,#ffed00);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white,#fff)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}"]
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
    theme: [{ type: Input }],
    value: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onDragEnd: [{ type: Output }],
    onChange: [{ type: Output }]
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
                    FormsModule,
                    DXCInputTextModule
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
                template: "<div class=\"spinnerContainer\" [ngClass] = \"{'overlayed': mode === 'overlay', 'smaller': mode === 'small', 'larger': mode === 'large'}\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    *ngIf=\"mode === 'overlay'\"\r\n  ></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode!=='small'\" [ngClass]=\"{'notOverlayed': mode !== 'overlay'}\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{label}}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">{{ value }}%</p>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;width:100vw;display:flex;position:fixed;top:0;left:0;justify-content:center;align-items:center;z-index:312}:host .spinnerContainer{height:inherit;width:inherit;position:relative;display:flex;align-items:center;justify-content:center}:host .spinnerContainer .backOverlay{width:100vw;height:100vh;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);position:fixed;top:0;left:0}:host .spinnerContainer.overlayed{width:140px;height:140px}:host .spinnerContainer.notOverlayed{height:auto;width:auto;position:fixed;top:0;left:0;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep svg{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{position:absolute;margin:0 auto;display:block;width:110px;font-size:12px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{width:100%;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;text-align:center;text-transform:uppercase}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}", ":host.light .spinnerContainer .backOverlay{background-color:#000000b3}:host.light .spinnerContainer .labelsContainer{color:var(--white,#fff)}:host.light .spinnerContainer .labelsContainer.notOverlayed{color:var(--black,#000)}:host.light .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white,#fff)}:host.light .mat-progress-spinner.spinner ::ng-deep circle,:host.light .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow,#ffed00)}", ":host.dark .spinnerContainer .backOverlay{background-color:#000000B3}:host.dark .spinnerContainer .labelsContainer{color:var(--white,#fff)}:host.dark .spinnerContainer .labelsContainer.overlayed{color:var(--white,#fff)}:host.dark .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white,#fff)}:host.dark .mat-progress-spinner.spinner ::ng-deep circle,:host.dark .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow,#ffed00)}"]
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
                    MatIconModule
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
            size: "fitContent"
        });
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.onChange = new EventEmitter();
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
        this.renderedChecked = this.checked;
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
        this.renderedChecked = this.checked;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChangeHandler($event) {
        this.onChange.emit($event.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.checked;
        }
        else {
            $event.checked = this.renderedChecked;
            $event.source._checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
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
          background-color: #66666666;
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
                template: "<mat-slide-toggle\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChangeHandler($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed,#d0011b)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey,#666);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black,#000)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey,#d9d9d9)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed,#ff6161)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow,#ffed00);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white,#fff);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white,#fff)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}"]
            }] }
];
/** @nocollapse */
DxcSwitchComponent.ctorParameters = () => [
    { type: CssUtils }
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
    onChange: [{ type: Output }]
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
                    FormsModule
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
        this.defaultInputs = new BehaviorSubject({
            mode: "filled",
            theme: "light",
            disableRipple: false,
            margin: null
        });
    }
    /**
     * @return {?}
     */
    get activeTabIndex() { return this._activeTabIndex; }
    /**
     * @param {?} value
     * @return {?}
     */
    set activeTabIndex(value) {
        this._activeTabIndex = coerceNumberProperty(value);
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
        this.renderedActiveTabIndex = this.activeTabIndex;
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
        this.renderedActiveTabIndex = this.activeTabIndex;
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
    onSelectedTabChangeHandler($event) {
        this.setActiveTab();
    }
    /**
     * @return {?}
     */
    setActiveTab() {
        if (this.activeTabIndex) {
            this.tabGroup.selectedIndex = this.renderedActiveTabIndex;
        }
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
        this.setActiveTab();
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
                template: "<mat-tab-group\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [selectedIndex]=\"renderedActiveTabIndex\"\r\n  (selectedTabChange)=\"onSelectedTabChangeHandler($event)\"\r\n  >\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                providers: [CssUtils],
                styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:flex;flex-direction:column;align-items:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:flex;flex-direction:column;align-items:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black,#000);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey,#d9d9d9) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey,#666);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey,#d9d9d9)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black,#000)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white,#fff)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white,#fff)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black,#000);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey,#666) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey,#666) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey,#666)}"]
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
    activeTabIndex: [{ type: Input }],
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
                    FormsModule
                ],
                exports: [DxcTabsComponent, DxcTabComponent],
                entryComponents: [MatTab, MatTabGroup]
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
    ngOnInit() {
        this.renderedSelected = this.selected;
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
        this.iconPosition === "after" ? "after" : "before";
        this.renderedSelected = this.selected;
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
        this.onClick.emit($event.source._checked);
        if (this.selected === undefined || this.selected === null) {
            this.renderedSelected = $event.source._checked;
        }
        else {
            $event.source._checked = this.renderedSelected;
        }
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
                template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  [checked]=\"renderedSelected\"\r\n  (change)=\"onClickHandler($event)\"\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack,lightBlack);color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white,#fff);border-color:var(--white,#fff)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}"]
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
                    MatButtonToggleModule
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
                template: "<dxc-transactions\r\n  *ngIf=\"uploadedVisibility()\"\r\n  [successfulCount]=\"getSuccessfullyUploadedFiles()\"\r\n  [filesSummary]=\"uploadedFiles\"\r\n></dxc-transactions>\r\n<dxc-drag-and-drop\r\n  *ngIf=\"toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n></dxc-drag-and-drop>\r\n<dxc-files-to-upload\r\n  data-testid=\"filesToUpload\"\r\n  *ngIf=\"!toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  [filesToUpload]=\"getFilesToUpload()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n  (upload)=\"handleUpload()\"\r\n></dxc-files-to-upload>\r\n",
                styles: [":host{box-shadow:0 3px 6px #00000029;width:100%;border-radius:4px;height:400px;display:flex}"]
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
                template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      data-testid=\"fileInput\"\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:flex;flex-direction:column;align-items:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey,#666);margin-bottom:20px}"]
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
                styles: [":host{display:block;width:inherit;height:calc(400px - 73px)}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .previewContainer{overflow-y:auto;display:block;padding:20px;height:287px}"]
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
                styles: [":host{padding:25px 60px 25px 40px;display:flex;justify-content:space-between;border-bottom:1px solid var(--lightGrey,#d9d9d9)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite,#eee)}:host:hover .removeIcon{display:flex;align-items:center;cursor:pointer}:host .info{display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:flex;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:flex;flex-direction:column;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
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
                styles: [":host{display:block}:host .dragAndDropLabel{display:flex;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey,#666)}:host .uploadButtons{display:flex;align-items:center;justify-content:flex-end}"]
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
                styles: [":host{width:35%;padding:46px 0 20px 65px;overflow-y:auto}:host::-webkit-scrollbar{width:3px}:host::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .filesSummary{margin-top:30px}:host .header{display:flex;flex-direction:column}:host .header .uploadedLabel{letter-spacing:.26px;color:#000000DE;margin-bottom:4px}:host .header .successCount{font-size:12px;color:var(--darkGrey,#666)}:host .header .successCount span{font-weight:700}"]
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
                styles: [":host{display:flex;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:flex;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed,#d0011b)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed,#d0011b)}"]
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
        this.stickAtPx = 0;
        this.disableTabsRipple = false;
    }
    ;
    ;
    /**
     * @return {?}
     */
    get disableTabsRipple() { return this._disableTabsRipple; }
    /**
     * @param {?} value
     * @return {?}
     */
    set disableTabsRipple(value) {
        this._disableTabsRipple = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    get stickAtPx() { return this._stickAtPx; }
    /**
     * @param {?} value
     * @return {?}
     */
    set stickAtPx(value) {
        this._stickAtPx = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get sections() { return this._sections; }
    /**
     * @param {?} value
     * @return {?}
     */
    set sections(value) {
        this._sections = coerceArray(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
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
            this.tabId = +sectionId;
        }
        else {
            this.tabId = 0;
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
                template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\"\r\n        [activeTabIndex]=\"tabId\"\r\n        >\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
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
    get currentPage() { return this._currentPage; }
    /**
     * @param {?} value
     * @return {?}
     */
    set currentPage(value) {
        this._currentPage = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get itemsPerPage() { return this._itemsPerPage; }
    /**
     * @param {?} value
     * @return {?}
     */
    set itemsPerPage(value) {
        this._itemsPerPage = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get totalItems() { return this._totalItems; }
    /**
     * @param {?} value
     * @return {?}
     */
    set totalItems(value) {
        this._totalItems = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get paginationActions() { return this._paginationActions; }
    /**
     * @param {?} value
     * @return {?}
     */
    set paginationActions(value) {
        this._paginationActions = coerceArray(value);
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
        this.firstFunction.emit(1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onNextHandler($event) {
        this.nextFunction.emit(+this.currentPage + 1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onPrevHandler($event) {
        this.prevFunction.emit(+this.currentPage - 1);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onLastHandler($event) {
        this.lastFunction.emit(this.totalPages);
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
                template: "<div class=\"paginator-container\">\r\n  <div class=\"labels-container\">\r\n    <span class=\"total-items-container\">\r\n      {{minItemsPerPage}} to {{maxItemsPerPage}} of {{totalItems}}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showFirst\" mode=\"flat\" (onClick)=\"onFirstHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"firstImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showPrev\" mode=\"flat\" (onClick)=\"onPrevHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"prevImgSrc\" [disabled]=\"currentPageInternal === 1\"></dxc-button>\r\n    <span>\r\n      Page: {{ currentPageInternal }} of {{ totalPages }}\r\n    </span>\r\n    <dxc-button type=\"button\" *ngIf=\"showNext\" mode=\"flat\" (onClick)=\"onNextHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"nextImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n    <dxc-button type=\"button\" *ngIf=\"showLast\" mode=\"flat\" (onClick)=\"onLastHandler($event)\" size=\"small\"\r\n      [margin]=\"buttonMargin\" [iconSrc]=\"lastImgSrc\" [disabled]=\"currentPageInternal === totalPages\"></dxc-button>\r\n  </div>\r\n</div>\r\n",
                styles: [".pagination{margin-top:20px;display:flex;flex-direction:row;justify-content:center;align-items:center}.paginator-container{display:flex;height:64px;background-color:#eee}.paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}.total-items-container{margin-right:30px}.labels-container{display:flex;width:100%;justify-content:flex-end;align-items:center;margin:0 40px 0 20px;font-size:14px}"]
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
 * Generated from: lib/dxc-wizard/dxc-wizard.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcWizardComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.onStepClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        this.innerCurrentStep = this.currentStep || 0;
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
     * @param {?} i
     * @return {?}
     */
    handleStepClick(i) {
        if (this.currentStep == null) {
            this.innerCurrentStep = i;
        }
        if (this.onStepClick) {
            this.onStepClick.emit(i);
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
        ${this.utils.getMargins(inputs.margin)}
        display: inline-flex;
        flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
        justify-content: center;
        ${inputs.mode === "vertical" ? "height: 500px" : "width: 100%"};
    `;
    }
}
DxcWizardComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-wizard',
                template: "<dxc-step \r\n    *ngFor=\"let step of steps; let i = index\"\r\n    [label]=\"step.label\"\r\n    [description]=\"step.description\"\r\n    [iconSrc]=\"step.iconSrc\"\r\n    [disabled]=\"step.disabled\"\r\n    [valid]=\"step.valid\"\r\n    [position]=\"i\"\r\n    [isCurrent]=\"i === innerCurrentStep\"\r\n    [isFirst]=\"i === 0\"\r\n    [isLast]=\"i === this.steps.length-1\"\r\n    [mode]=\"mode ? mode : 'horizontal'\"\r\n    [theme]=\"theme ? theme : 'light'\"\r\n    [currentStep]=\"innerCurrentStep\"\r\n    (click)=\"!step.disabled ? handleStepClick(i) : ''\">\r\n</dxc-step>",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcWizardComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcWizardComponent.propDecorators = {
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    currentStep: [{ type: Input }],
    margin: [{ type: Input }],
    steps: [{ type: Input }],
    onStepClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-step/dxc-step.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcStepComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.validIcon = "../../../assets/valid_icon.svg";
        this.invalidIcon = "../../../assets/invalid_icon.svg";
        this.defaultInputs = new BehaviorSubject({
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
     * @return {?}
     */
    ngDoCheck() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      ${inputs.mode === "vertical" ? "" : "align-items: center;"}
      flex-grow: ${inputs.isLast ? "0" : "1"};
      flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
      ${inputs.mode === "vertical" ? "width: 100%;" : ""}

      .step {
        border: none;
        background: inherit;
        display: flex;
        justify-content: flex-start;
        align-items: center;
        margin: ${inputs.isFirst ?
            inputs.mode === "vertical" ? "0 0 25px 0" : "0 25px 0 0"
            : inputs.isLast ?
                inputs.mode === "vertical" ? "25px 0 0 0" : "0 0 0 25px"
                : inputs.mode === "vertical" ? "25px 0" : "0 25px"};

        padding: 0px;
        ${inputs.disabled ? "cursor: not-allowed;" : ""}

        &:focus {
          outline: none;
        }

        &:hover {
          ${inputs.disabled ? "" : "cursor: pointer;"}
        }
      }

      .stepHeader {
        position: relative;
        display: inline-flex;
        padding-bottom: 3px;
      }

      .iconContainer {
        width: ${!inputs.isCurrent && !inputs.disabled ? "32px" : "36px"};
        height: ${!inputs.isCurrent && !inputs.disabled ? "32px" : "36px"};

        ${!inputs.isCurrent && !inputs.disabled ?
            `border: 2px solid ${inputs.theme === "light" ? "#000000" : "#FFFFFF"};` :
            ""}

        ${inputs.disabled ?
            "background: #D9D9D9 0% 0% no-repeat padding-box;" : ""}

        ${inputs.isCurrent ?
            "background: #FFED00 0% 0% no-repeat padding-box;" : ""}

        border-radius: 45px;
        display: flex;
        justify-content: center;
        align-items: center;
      }

      .icon {
        width: 19px;
        height: 19px;
      }

      .number {
        font: Normal 16px/22px Open Sans;
        letter-spacing: 0.77px;
        color: ${!inputs.isCurrent && !inputs.disabled ?
            inputs.theme === "light" ? "#000000" : "#FFFFFF"
            : inputs.isCurrent ? "#000000" : "#666666"};
        opacity: 1;
        margin: 0;
      }

      .validityIcon {
        width: 18px;
        height: 18px;
        position: absolute;
        bottom: 0px;
        right: 0px;
      }

      .infoContainer {
        margin-left: 10px;
        color: ${inputs.theme === "light" ?
            inputs.position <= inputs.currentStep ? "#000000" : "#666666" :
            inputs.position <= inputs.currentStep ? "#FFFFFF" : "#D9D9D9"};
      }

      .label {
        text-align: left;
        font: Normal 16px/22px Open Sans;
        letter-spacing: 0.77px;
        color: inherit;
        margin: 0;
      }

      .description {
        text-align: left;
        font: Normal 12px/17px Open Sans;
        letter-spacing: 0.58px;
        color: inherit;
        margin: 0;
      }

      .stepSeparator {
        width: ${inputs.mode === "horizontal" ? "" : "0"};
        height: ${inputs.mode === "horizontal" ? "0" : ""};
        ${inputs.mode === "vertical" ? "margin: 0 18px;" : ""}
        border: 1px solid #D9D9D9;
        opacity: 1;
        flex-grow: 1;
      }
    `;
    }
}
DxcStepComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-step',
                template: "<button class=\"step\" [disabled]=\"disabled\">\r\n    <div class=\"stepHeader\">\r\n        <div class=\"iconContainer\">\r\n            <img class=\"icon\" *ngIf=\"iconSrc; else numberBlock\" [src]=\"iconSrc\" />\r\n            <ng-template #numberBlock>\r\n                <p class=\"number\">{{position+1}}</p>\r\n            </ng-template>\r\n        </div>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && valid\"\r\n            [src]=\"validIcon\"/>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && !valid\"\r\n            [src]=\"invalidIcon\"/>  \r\n    </div>\r\n    <div class=\"infoContainer\" *ngIf=\"label || description\">\r\n        <p class=\"label\" *ngIf=\"label\"> {{label}}</p>\r\n        <p class=\"description\" *ngIf=\"description\">{{description}}</p>\r\n    </div>\r\n</button>\r\n<div class=\"stepSeparator\" *ngIf=\"!isLast\"></div>"
            }] }
];
/** @nocollapse */
DxcStepComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcStepComponent.propDecorators = {
    label: [{ type: Input }],
    description: [{ type: Input }],
    iconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    valid: [{ type: Input }],
    position: [{ type: Input }],
    isCurrent: [{ type: Input }],
    isFirst: [{ type: Input }],
    isLast: [{ type: Input }],
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    currentStep: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-wizard.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcWizardModule {
}
DxcWizardModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcWizardComponent, DxcStepComponent],
                imports: [
                    CommonModule
                ],
                exports: [DxcWizardComponent, DxcStepComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-link/dxc-link.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcLinkComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      a {
        ${this.utils.getMargins(inputs.margin)}

        display: inline-flex;
        align-items: center;
        max-width: 100%;
        font-size: 16px;
        padding-bottom: 2px;
        text-decoration: none;

        ${inputs.underlined
            ? `padding-bottom: 1px !important;
        border-bottom: 1px solid;`
            : ``}

        ${inputs.disabled ? "pointer-events: none;" : ""}

        color: ${inputs.disabled
            ? inputs.theme === "light"
                ? "var(--disabledLightTheme, #525252)"
                : "var(--disabledDarkTheme, #959595)"
            : !inputs.inheritColor
                ? inputs.theme === "light"
                    ? "var(--lightThemeLink, #006BF6)"
                    : "var(--darkThemeLink, #4797FF)"
                : inputs.theme === "dark"
                    ? "var(--white, #FFFFFF)"
                    : `inherit`} !important;

        ${this.getStateStyles(inputs)}

        img {
          width: 16px;
          height: 16px;
        }
        .icon-before {
          margin-right: 6px;
        }
        .icon-after {
          margin-left: 6px;
        }
      }
    `;
    }
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    getStateStyles(inputs) {
        return css `
      &:hover {
        color: ${inputs.theme === "light"
            ? `var(--lightThemeLink, #006BF6)`
            : `var(--darkThemeLink, #4797FF)`} !important;
        text-decoration: none;
        padding-bottom: 1px !important;
        border-bottom: 1px solid;
        cursor: pointer;
      }

      &:visited {
        ${!inputs.disabled
            ? `color: ${inputs.theme === "light"
                ? `var(--lightVisitedLink, #8800F6)`
                : `var(--darkVisitedLink, #C175FF)`} !important;`
            : ""}
      }
    `;
    }
}
DxcLinkComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-link",
                template: "<a\r\n  [href]=\"href\"\r\n  [target]=\"newWindow? '_blank' : '_self'\"\r\n>\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  {{text}}\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'after'\"\r\n    class=\"icon-after\"\r\n  />\r\n</a>",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcLinkComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcLinkComponent.propDecorators = {
    theme: [{ type: Input }],
    underlined: [{ type: Input }],
    inheritColor: [{ type: Input }],
    disabled: [{ type: Input }],
    text: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    href: [{ type: Input }],
    newWindow: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-link/dxc-link.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcLinkModule {
}
DxcLinkModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcLinkComponent],
                imports: [
                    CommonModule
                ],
                exports: [DxcLinkComponent]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-sidenav/dxc-sidenav.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSidenavComponent {
    /**
     * @param {?} utils
     * @param {?} cdr
     */
    constructor(utils, cdr) {
        this.utils = utils;
        this.cdr = cdr;
        this.mode = "overlay";
        this._displayArrow = true;
        this.defaultInputs = new BehaviorSubject({
            arrowDistance: "",
            padding: null,
            displayArrow: true
        });
    }
    /**
     * @return {?}
     */
    get displayArrow() {
        return this._displayArrow;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set displayArrow(value) {
        this._displayArrow = coerceBooleanProperty(value);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        if (this.isResponsive === false && this.displayArrow === false) {
            this.isShown = true;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    /**
     * @return {?}
     */
    arrowClicked() {
        this.isShown = !this.isShown;
        this.updateCss();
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
        if (this.sidenav) {
            this.updateCss();
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.updateCss();
        this.cdr.detectChanges();
    }
    /**
     * @return {?}
     */
    updateCss() {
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
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .sidenavContainerClass {
        display: flex;
        position: relative;

        .sidenavArrow {
          width: 42px;
          height: 42px;
          background-color: #D9D9D980;
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          position: absolute;
          left: ${inputs.innerWidth <= responsiveSizes.tablet
            ? "calc(60% - 21px)"
            : "279px"};
          top: ${inputs.arrowDistance ? inputs.arrowDistance : "calc(50% - 21px)"};
          transform: ${inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? inputs.innerWidth <= responsiveSizes.tablet
                    ? "translateX(-" + (inputs.innerWidth * 0.6) + "px)"
                    : "translateX(-297px)"
                : ""};
          transition: transform 0.4s ease-in-out;
          cursor: pointer;
          z-index: ${inputs.mode === "overlay" || this.isResponsive ? "401" : "auto"};
          .sidenavArrowImage {
            height: 18px;
            width: 18px;
            display: flex;
            align-items: center;
            margin-left: ${inputs.isShown ? "0px" : "10px"};
            transform: ${inputs.isShown ? "rotate(-180deg)" : "rotate(0deg)"};
            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;
          }
        }

        dxc-sidenav-menu {
          display: flex;
          flex-direction: column;
          background-color: #f8f8f8;
          width: ${inputs.innerWidth <= responsiveSizes.tablet ? "60%" : "300px"};
          box-sizing: border-box;
          ${this.utils.getPaddings(inputs.padding)}
          z-index: ${inputs.mode === "overlay" || inputs.isResponsive ? "400" : "auto"};
          transform: ${inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? "translateX(-100%)"
                : ""};
          opacity: ${inputs.isShown ? "1" : "0"};
          visibility: ${inputs.isShown ? "visible" : "hidden"};
          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;
        }

        dxc-sidenav-content {
          box-sizing: border-box;
          flex-grow: 1;
          height: 100%;
          ${this.utils.getPaddings(inputs.padding)}
          margin-left: ${inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? ""
            : !inputs.isResponsive
                ? "-300px"
                : "-60%"};
          transition: margin 0.4s ease-in-out;
          width: ${inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? "calc(100% - 300px)"
            : "calc(100%)"};
        }
      }
    `;
    }
}
DxcSidenavComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav",
                template: "<div [class]=\"className\">\r\n  <div #sidenavContainer class=\"sidenavContainerClass\">\r\n    <ng-content></ng-content>\r\n    <div *ngIf=\"displayArrow || isResponsive\" class=\"sidenavArrow\" (click)=\"arrowClicked()\">\r\n      <span class=\"sidenavArrowImage\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"15.995\"\r\n          height=\"10.01\"\r\n          viewBox=\"0 0 15.995 10.01\"\r\n        >\r\n          <path\r\n            id=\"arrow-to-right\"\r\n            d=\"M17.71,11.29l-4-4a1,1,0,0,0-1.42,1.42L14.59,11H3a1,1,0,0,0,0,2H14.59l-2.3,2.29a1,1,0,1,0,1.42,1.42l4-4a1.034,1.034,0,0,0,0-1.42Z\"\r\n            transform=\"translate(-2 -6.996)\"\r\n          />\r\n        </svg>\r\n      </span>\r\n    </div>\r\n  </div>\r\n</div>",
                providers: [CssUtils],
                styles: [":host{width:100%}"]
            }] }
];
/** @nocollapse */
DxcSidenavComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcSidenavComponent.propDecorators = {
    arrowDistance: [{ type: Input }],
    mode: [{ type: Input }],
    padding: [{ type: Input }],
    displayArrow: [{ type: Input }],
    sidenav: [{ type: ViewChild, args: ["sidenavContainer", { static: false },] }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-sidenav/dxc-sidenav-menu/dxc-sidenav-menu.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcSidenavMenuComponent {
    /**
     * @param {?} cdRef
     */
    constructor(cdRef) {
        this.cdRef = cdRef;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
    }
}
DxcSidenavMenuComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav-menu",
                template: "<ng-content></ng-content>"
            }] }
];
/** @nocollapse */
DxcSidenavMenuComponent.ctorParameters = () => [
    { type: ChangeDetectorRef }
];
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
class DxcSidenavContentComponent {
    /**
     * @param {?} cdRef
     */
    constructor(cdRef) {
        this.cdRef = cdRef;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
    }
}
DxcSidenavContentComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav-content",
                template: "<ng-content></ng-content>"
            }] }
];
/** @nocollapse */
DxcSidenavContentComponent.ctorParameters = () => [
    { type: ChangeDetectorRef }
];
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
class DxcSideNavModule {
}
DxcSideNavModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcSidenavComponent,
                    DxcSidenavMenuComponent,
                    DxcSidenavContentComponent
                ],
                imports: [CommonModule],
                exports: [
                    DxcSidenavComponent,
                    DxcSidenavMenuComponent,
                    DxcSidenavContentComponent
                ]
            },] }
];

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-heading/dxc-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcHeadingComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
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
        if (this.level == null) {
            this.level = 1;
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
        if (this.level == null) {
            this.level = 1;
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
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .container {
        ${this.utils.getMargins(inputs.margin)}
      }

      font-family: "Open Sans", sans-serif;
      color: ${inputs.theme === "light"
            ? "var(--lightThemeHeading, #000000DE)"
            : "var(--darkThemeHeading, #FFFFFF)"};

      h1 {
        font-size: 60px;
        line-height: 82px;
        font-weight: ${inputs.weight === "light" || inputs.weight == null
            ? 200
            : inputs.weight === "normal"
                ? 400
                : 600};
        letter-spacing: -0.53px;
      }

      h2,
      h3,
      h4,
      h5 {
        font-weight: ${inputs.weight === "normal" || inputs.weight == null
            ? 400
            : inputs.weight === "light"
                ? 200
                : 600};
      }

      h2 {
        font-size: 48px;
        line-height: 65px;
        letter-spacing: 0px;
      }

      h3 {
        font-size: 34px;
        line-height: 46px;
        letter-spacing: 0.24px;
      }

      h4 {
        font-size: 24px;
        line-height: 33px;
        letter-spacing: 0px;
      }

      h5 {
        font-size: 20px;
        line-height: 27px;
        letter-spacing: 0.26px;
      }
    `;
    }
}
DxcHeadingComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-heading",
                template: "<div class=\"container\">\r\n  <h1 *ngIf=\"level === 1\">{{ text }}</h1>\r\n  <h2 *ngIf=\"level === 2\">{{ text }}</h2>\r\n  <h3 *ngIf=\"level === 3\">{{ text }}</h3>\r\n  <h4 *ngIf=\"level === 4\">{{ text }}</h4>\r\n  <h5 *ngIf=\"level === 5\">{{ text }}</h5>\r\n</div>\r\n",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcHeadingComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcHeadingComponent.propDecorators = {
    theme: [{ type: Input }],
    level: [{ type: Input }],
    text: [{ type: Input }],
    weight: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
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

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-heading/dxc-heading.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class DxcHeadingModule {
}
DxcHeadingModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcHeadingComponent],
                imports: [
                    CommonModule
                ],
                exports: [DxcHeadingComponent]
            },] }
];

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
const DXC_RESULTSET_TABLE = new InjectionToken('DXC_RESULTSET_TABLE');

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
const CDK_ROW_TEMPLATE = `<ng-container cdkCellOutlet></ng-container>`;
/**
 * Base class for the CdkHeaderRowDef and CdkRowDef that handles checking their columns inputs
 * for changes and notifying the table.
 * @abstract
 */
class BaseRowDef {
    /**
     * @param {?} template
     * @param {?} _differs
     */
    constructor(template, _differs) {
        this.template = template;
        this._differs = _differs;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        // Create a new columns differ if one does not yet exist. Initialize it based on initial value
        // of the columns property or an empty array if none is provided.
        if (!this._columnsDiffer) {
            /** @type {?} */
            const columns = (changes['columns'] && changes['columns'].currentValue) || [];
            this._columnsDiffer = this._differs.find(columns).create();
            this._columnsDiffer.diff(columns);
        }
    }
}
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
class DxcRowDef extends BaseRowDef {
    // TODO(andrewseguin): Add an input for providing a switch function to determine
    //   if this template should be used.
    /**
     * @param {?} template
     * @param {?} _differs
     * @param {?=} _table
     */
    constructor(template, _differs, _table) {
        super(template, _differs);
        this._table = _table;
    }
}
DxcRowDef.decorators = [
    { type: Directive, args: [{
                selector: '[dxcRowDef]',
                inputs: ['columns: dxcRowDefColumns', 'when: dxcRowDefWhen'],
            },] }
];
/** @nocollapse */
DxcRowDef.ctorParameters = () => [
    { type: TemplateRef },
    { type: IterableDiffers },
    { type: undefined, decorators: [{ type: Inject, args: [DXC_RESULTSET_TABLE,] }, { type: Optional }] }
];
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
class DxcCellOutlet {
    /**
     * @param {?} _viewContainer
     */
    constructor(_viewContainer) {
        this._viewContainer = _viewContainer;
        DxcCellOutlet.mostRecentCellOutlet = this;
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        // If this was the last outlet being rendered in the view, remove the reference
        // from the static property after it has been destroyed to avoid leaking memory.
        if (DxcCellOutlet.mostRecentCellOutlet === this) {
            DxcCellOutlet.mostRecentCellOutlet = null;
        }
    }
}
/**
 * Static property containing the latest constructed instance of this class.
 * Used by the CDK table when each CdkHeaderRow and CdkRow component is created using
 * createEmbeddedView. After one of these components are created, this property will provide
 * a handle to provide that component's cells and context. After init, the CdkCellOutlet will
 * construct the cells with the provided context.
 */
DxcCellOutlet.mostRecentCellOutlet = null;
DxcCellOutlet.decorators = [
    { type: Directive, args: [{ selector: '[cdkCellOutlet]' },] }
];
/** @nocollapse */
DxcCellOutlet.ctorParameters = () => [
    { type: ViewContainerRef }
];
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
    return Error(`Could not find column with id "${id}".`);
}
/**
 * Returns an error to be thrown when two column definitions have the same name.
 * \@docs-private
 * @param {?} name
 * @return {?}
 */
function getTableDuplicateColumnNameError(name) {
    return Error(`Duplicate column definition name provided: "${name}".`);
}
/**
 * Returns an error to be thrown when there are multiple rows that are missing a when function.
 * \@docs-private
 * @return {?}
 */
function getTableMultipleDefaultRowDefsError() {
    return Error(`There can only be one default row without a when predicate function.`);
}
/**
 * Returns an error to be thrown when there are no matching row defs for a particular set of data.
 * \@docs-private
 * @param {?} data
 * @return {?}
 */
function getTableMissingMatchingRowDefError(data) {
    return Error(`Could not find a matching row definition for the` +
        `provided row data: ${JSON.stringify(data)}`);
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
    return Error(`Provided data source did not match an array, Observable, or DataSource`);
}
/**
 * Returns an error to be thrown when the text column cannot find a parent table to inject.
 * \@docs-private
 * @return {?}
 */
function getTableTextColumnMissingParentTableError() {
    return Error(`Text column could not find a parent table for registration.`);
}
/**
 * Returns an error to be thrown when a table text column doesn't have a name.
 * \@docs-private
 * @return {?}
 */
function getTableTextColumnMissingNameError() {
    return Error(`Table text column must have a name.`);
}

/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/services/sort.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
class SortService {
    constructor() {
        //Map with all header's state
        this.mapStatesHeaders = new Map();
    }
    /**
     * Get sorted list from given list, header's name and type of order ("asc" or "desc").
     * @param {?} collectionResource
     * @param {?} columnName
     * @param {?} order
     * @return {?}
     */
    getSortedList(collectionResource, columnName, order) {
        return collectionResource.sort(this.compareValues(columnName, order));
    }
    /**
     * Compare values for sorting with given order ("asc" or "desc") and header's name.
     * @private
     * @param {?} key
     * @param {?} order
     * @return {?}
     */
    compareValues(key, order) {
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
            let varA = (typeof a[key] === 'string') ? a[key].toUpperCase() : a[key];
            /** @type {?} */
            let varB = (typeof b[key] === 'string') ? b[key].toUpperCase() : b[key];
            /** @type {?} */
            let comparison = 0;
            if (varA > varB) {
                comparison = 1;
            }
            else if (varA < varB) {
                comparison = -1;
            }
            return ((order === 'desc') ? (comparison * -1) : comparison);
        });
    }
    /**
     * Set to default state the given header id (like "header-user").
     * @param {?} id
     * @return {?}
     */
    removeOtherSortings(id) {
        /** @type {?} */
        let columnName = id.split("-")[1];
        /** @type {?} */
        let className = id.split("-")[2];
        /** @type {?} */
        let spanIcon = document.getElementById(`iconSort-${columnName}-${className}`);
        spanIcon.innerHTML = this.getDefaultIcon(columnName);
        this.mapStatesHeaders.set(columnName, "default");
        document.getElementById(id).setAttribute("state", "default");
    }
    /**
     * Set default icon to the header.
     * @param {?} el
     * @return {?}
     */
    setDefaultIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDefaultIcon(columnName);
    }
    /**
     * Set asc icon to the header.
     * @param {?} el
     * @return {?}
     */
    setAscIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getAscIcon(columnName);
    }
    /**
     * Set desc icon to the header.
     * @param {?} el
     * @return {?}
     */
    setDescIconSort(el) {
        /** @type {?} */
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDescIcon(columnName);
    }
    /**
     * Return default icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getDefaultIcon(columnName) {
        return `<svg id="icon_default-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0z" fill="none"/><path d="M12 5.83L15.17 9l1.41-1.41L12 3 7.41 7.59 8.83 9 12 5.83zm0 12.34L8.83 15l-1.41 1.41L12 21l4.59-4.59L15.17 15 12 18.17z"/></svg>`;
    }
    /**
     * Return asc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getAscIcon(columnName) {
        return `<svg id="icon_asc-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M4 12l1.41 1.41L11 7.83V20h2V7.83l5.58 5.59L20 12l-8-8-8 8z"/></svg>`;
    }
    /**
     * Return desc icon for the given header.
     * @param {?} columnName
     * @return {?}
     */
    getDescIcon(columnName) {
        return `<svg id="icon_desc-${columnName}" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M20 12l-1.41-1.41L13 16.17V4h-2v12.17l-5.58-5.59L4 12l8 8 8-8z"/></svg>`;
    }
}
SortService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
SortService.ctorParameters = () => [];
/** @nocollapse */ SortService.ngInjectableDef = ɵɵdefineInjectable({ factory: function SortService_Factory() { return new SortService(); }, token: SortService, providedIn: "root" });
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
class DxcHeaderRowComponent {
    /**
     * @param {?} sortService
     */
    constructor(sortService) {
        this.sortService = sortService;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.setSortIcon();
        this.setStyle();
    }
    /**
     * Set style for sort header
     * @private
     * @return {?}
     */
    setStyle() {
        if (this.isSortable) {
            /** @type {?} */
            let divHeader = document.getElementById(`header-${this.columnName}-${this.parentClassName}`);
            divHeader.style.cursor = "pointer";
            divHeader.style.width = "fit-content";
        }
    }
    /**
     * Paint icon for sorting depending on header state (up for asc, down for desc and default)
     * @return {?}
     */
    setSortIcon() {
        if (this.isSortable) {
            /** @type {?} */
            let divHeader = document.getElementById(`header-${this.columnName}-${this.parentClassName}`);
            /** @type {?} */
            let spanIcon = document.getElementById(`iconSort-${this.columnName}-${this.parentClassName}`);
            switch (this.state) {
                case "up":
                    /** @type {?} */
                    let up = this.sortService.getAscIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', up);
                    divHeader.setAttribute("state", this.state);
                    break;
                case "down":
                    /** @type {?} */
                    let down = this.sortService.getDescIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', down);
                    divHeader.setAttribute("state", this.state);
                    break;
                default:
                    /** @type {?} */
                    let defaultIcon = this.sortService.getDefaultIcon(this.columnName);
                    spanIcon.insertAdjacentHTML('beforeend', defaultIcon);
                    divHeader.setAttribute("state", this.state);
                    break;
            }
        }
    }
}
DxcHeaderRowComponent.decorators = [
    { type: Component, args: [{
                selector: 'th',
                template: `<div ordering="{{isSortable}}" id="header-{{columnName}}-{{parentClassName}}">{{columnName}} <span id="iconSort-{{columnName}}-{{parentClassName}}" *ngIf="isSortable"></span></div>`,
                changeDetection: ChangeDetectionStrategy.Default,
                encapsulation: ViewEncapsulation.None,
                providers: [SortService]
            }] }
];
/** @nocollapse */
DxcHeaderRowComponent.ctorParameters = () => [
    { type: SortService }
];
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
class DxcRowComponent {
    constructor() { }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
DxcRowComponent.decorators = [
    { type: Component, args: [{
                selector: 'tr',
                template: `<ng-container cdkCellOutlet></ng-container>`,
                changeDetection: ChangeDetectionStrategy.Default,
                encapsulation: ViewEncapsulation.None
            }] }
];
/** @nocollapse */
DxcRowComponent.ctorParameters = () => [];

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
class DxcCellDef {
    /**
     * @param {?} template
     */
    constructor(template) {
        this.template = template;
    }
}
DxcCellDef.decorators = [
    { type: Directive, args: [{ selector: '[dxcCellDef]' },] }
];
/** @nocollapse */
DxcCellDef.ctorParameters = () => [
    { type: TemplateRef }
];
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
class DxcColumnDefBase {
}
/** @type {?} */
const _DxcColumnDefBase = DxcColumnDefBase;
/**
 * Column definition for the CDK table.
 * Defines a set of cells available for a table column.
 */
class DxcColumnDef extends _DxcColumnDefBase {
    /**
     * @param {?=} _table
     */
    constructor(_table) {
        super();
        this._table = _table;
    }
    /**
     * Unique name for this column.
     * @return {?}
     */
    get name() {
        return this._name;
    }
    /**
     * @param {?} name
     * @return {?}
     */
    set name(name) {
        // If the directive is set without a name (updated programatically), then this setter will
        // trigger with an empty string and should not overwrite the programatically set value.
        if (name) {
            this._name = name;
        }
    }
    /**
     * @return {?}
     */
    get isSortable() { return this._isSortable; }
    /**
     * @param {?} value
     * @return {?}
     */
    set isSortable(value) {
        if (value) {
            this._isSortable = coerceBooleanProperty(value);
        }
        else
            this._isSortable = false;
    }
}
DxcColumnDef.decorators = [
    { type: Directive, args: [{
                selector: '[dxcColumnDef]'
            },] }
];
/** @nocollapse */
DxcColumnDef.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [DXC_RESULTSET_TABLE,] }, { type: Optional }] }
];
DxcColumnDef.propDecorators = {
    name: [{ type: Input, args: ['dxcColumnDef',] }],
    isSortable: [{ type: Input, args: ['isSortable',] }],
    cell: [{ type: ContentChild, args: [DxcCellDef, { static: true },] }]
};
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
class PaginationService {
    constructor() {
        this.start = 0;
        this.end = 5;
    }
    /**
     * @param {?} pageNumber
     * @param {?} itemsPerPage
     * @param {?} callback
     * @return {?}
     */
    calculatePagination(pageNumber, itemsPerPage, callback) {
        if (pageNumber === 0) {
            callback({ start: 0, end: 5 });
        }
        this.start = pageNumber * itemsPerPage - itemsPerPage;
        this.end = pageNumber * itemsPerPage;
        callback({ start: this.start, end: this.end });
    }
    /**
     * @return {?}
     */
    getCurrentStart() {
        return this.start;
    }
    /**
     * @return {?}
     */
    getCurrentEnd() {
        return this.end;
    }
}
PaginationService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
PaginationService.ctorParameters = () => [];
/** @nocollapse */ PaginationService.ngInjectableDef = ɵɵdefineInjectable({ factory: function PaginationService_Factory() { return new PaginationService(); }, token: PaginationService, providedIn: "root" });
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
class HeaderOutlet {
    /**
     * @param {?} viewContainer
     * @param {?} elementRef
     */
    constructor(viewContainer, elementRef) {
        this.viewContainer = viewContainer;
        this.elementRef = elementRef;
    }
}
HeaderOutlet.decorators = [
    { type: Directive, args: [{ selector: '[headerOutlet]' },] }
];
/** @nocollapse */
HeaderOutlet.ctorParameters = () => [
    { type: ViewContainerRef },
    { type: ElementRef }
];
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
class DataRowOutlet {
    /**
     * @param {?} viewContainer
     * @param {?} elementRef
     */
    constructor(viewContainer, elementRef) {
        this.viewContainer = viewContainer;
        this.elementRef = elementRef;
    }
}
DataRowOutlet.decorators = [
    { type: Directive, args: [{ selector: '[rowOutlet]' },] }
];
/** @nocollapse */
DataRowOutlet.ctorParameters = () => [
    { type: ViewContainerRef },
    { type: ElementRef }
];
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
class RowViewRef extends EmbeddedViewRef {
}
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
const CDK_TABLE_TEMPLATE = `
    <dxc-table [margin]="margin">
      <ng-container headerOutlet></ng-container>
      <ng-container rowOutlet></ng-container>
    </dxc-table>

    <dxc-paginator *ngIf="totalItems !== null"
      [totalItems]="totalItems"
      [itemsPerPage]="itemsPerPage"
      [currentPage]="page"
      (nextFunction)="navigate($event, 'next')"
      (prevFunction)="navigate($event, 'prev')"
      (firstFunction)="navigate($event, 'first')"
      (lastFunction)="navigate($event, 'last')"
    ></dxc-paginator>


`;
/**
 * A data table that can render a header row, data rows, and a footer row.
 * Uses the dataSource input to determine the data to be rendered. The data can be provided either
 * as a data array, an Observable stream that emits the data array to render, or a DataSource with a
 * connect function that will return an Observable stream that emits the data array to render.
 * @template T
 */
class DxcResultTable {
    /**
     * @param {?} _differs
     * @param {?} _changeDetectorRef
     * @param {?} _elementRef
     * @param {?} role
     * @param {?} _dir
     * @param {?} _document
     * @param {?} resolver
     * @param {?} paginationService
     * @param {?} sortService
     */
    constructor(_differs, _changeDetectorRef, _elementRef, role, _dir, _document, resolver, paginationService, sortService) {
        this._differs = _differs;
        this._changeDetectorRef = _changeDetectorRef;
        this._elementRef = _elementRef;
        this._dir = _dir;
        this.resolver = resolver;
        this.paginationService = paginationService;
        this.sortService = sortService;
        this.itemsPerPage = 5;
        this.collectionData = new BehaviorSubject([]);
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
        this._onDestroy = new Subject();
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
        this.viewChange = new BehaviorSubject({ start: 0, end: Number.MAX_VALUE });
        if (!role) {
            this._elementRef.nativeElement.setAttribute('role', 'grid');
        }
        this._document = _document;
        this._isNativeHtmlTable = this._elementRef.nativeElement.nodeName === 'TABLE';
        this.setClassName();
    }
    /**
     * @return {?}
     */
    get collectionResource() { return this._collectionResource; }
    /**
     * @param {?} value
     * @return {?}
     */
    set collectionResource(value) {
        this._collectionResource = coerceArray(value);
    }
    /**
     * Tracking function that will be used to check the differences in data changes. Used similarly
     * to `ngFor` `trackBy` function. Optimize row operations by identifying a row based on its data
     * relative to the function to know if a row should be added/removed/moved.
     * Accepts a function that takes two parameters, `index` and `item`.
     * @return {?}
     */
    get trackBy() {
        return this._trackByFn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    set trackBy(fn) {
        if (isDevMode() && fn != null && typeof fn !== 'function' && (/** @type {?} */ (console)) &&
            (/** @type {?} */ (console.warn))) {
            console.warn(`trackBy must be a function, but received ${JSON.stringify(fn)}.`);
        }
        this._trackByFn = fn;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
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
        (_i, dataRow) => {
            return this.trackBy ? this.trackBy(dataRow.dataIndex, dataRow.data) : dataRow;
        }));
    }
    /**
     * @return {?}
     */
    ngAfterContentChecked() {
        // Cache the row and column definitions gathered by ContentChildren and programmatic injection.
        //this._cacheRowDefs();
        this._cacheColumnDefs();
        // Render updates if the list of columns have been changed for the header, row, or footer defs.
        // If there is a data source and row definitions, connect to the data source unless a
        // connection has already been made.
        if (this.dataSource && !this._renderChangeSubscription) {
            this._observeRenderChanges();
        }
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this._headerOutlet.viewContainer.clear();
        this._rowOutlet.viewContainer.clear();
        this._cachedRenderRowsMap.clear();
        this._onDestroy.next();
        this._onDestroy.complete();
        if (isDataSource(this.dataSource)) {
            this.dataSource.disconnect(this);
        }
    }
    /**
     * @return {?}
     */
    renderHeaders() {
        this._headerOutlet.viewContainer.clear();
        if (this._columnDefsByName !== null) {
            this._columnDefsByName.forEach((/**
             * @param {?} value
             * @param {?} key
             * @return {?}
             */
            (value, key) => {
                /** @type {?} */
                const factory = this.resolver.resolveComponentFactory(DxcHeaderRowComponent);
                /** @type {?} */
                const viewRef = this._headerOutlet.viewContainer.createComponent(factory);
                viewRef.instance.columnName = key;
                viewRef.instance.isSortable = value._isSortable; //Save if header is sortable in the created component
                viewRef.instance.state = this.getMapStateHeaders().get(key); //Get header's current state for sorting and save it in the created component
                viewRef.instance.parentClassName = this.className; // just in case there ar more tables in the page
                if (!this.displayedColumns.includes(key)) {
                    this.displayedColumns.push(key);
                }
            }));
        }
    }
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
    renderRows() {
        this._renderRows = this._getAllRenderRows();
        /** @type {?} */
        const changes = this._dataDiffer.diff(this._renderRows);
        if (!changes) {
            return;
        }
        /** @type {?} */
        const viewContainer = this._rowOutlet.viewContainer;
        changes.forEachOperation((/**
         * @param {?} record
         * @param {?} prevIndex
         * @param {?} currentIndex
         * @return {?}
         */
        (record, prevIndex, currentIndex) => {
            if (record.previousIndex == null) {
                this._insertRow(record.item, (/** @type {?} */ (currentIndex)));
            }
            else if (currentIndex == null) {
                viewContainer.remove((/** @type {?} */ (prevIndex)));
            }
            else {
                /** @type {?} */
                const view = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (prevIndex)))));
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
        (record) => {
            /** @type {?} */
            const rowView = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (record.currentIndex)))));
            rowView.context.$implicit = record.item.data;
        }));
    }
    /**
     * Get the list of RenderRow objects to render according to the current list of data and defined
     * row definitions. If the previous list already contained a particular pair, it should be reused
     * so that the differ equates their references.
     * @private
     * @return {?}
     */
    _getAllRenderRows() {
        /** @type {?} */
        const renderRows = [];
        // Store the cache and create a new one. Any re-used RenderRow objects will be moved into the
        // new cache while unused ones can be picked up by garbage collection.
        /** @type {?} */
        const prevCachedRenderRows = this._cachedRenderRowsMap;
        this._cachedRenderRowsMap = new Map();
        // For each data object, get the list of rows that should be rendered, represented by the
        // respective `RenderRow` object which is the pair of `data` and `CdkRowDef`.
        for (let i = 0; i < this._data.length; i++) {
            /** @type {?} */
            let data = this._data[i];
            /** @type {?} */
            const renderRowsForData = this._getRenderRowsForData(data, i, prevCachedRenderRows.get(data));
            if (!this._cachedRenderRowsMap.has(data)) {
                this._cachedRenderRowsMap.set(data, new WeakMap());
            }
            for (let j = 0; j < renderRowsForData.length; j++) {
                /** @type {?} */
                let renderRow = renderRowsForData[j];
                /** @type {?} */
                const cache = (/** @type {?} */ (this._cachedRenderRowsMap.get(renderRow.data)));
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
    }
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
    _getRenderRowsForData(data, dataIndex, cache) {
        return this.displayedColumns.map((/**
         * @param {?} rowDef
         * @return {?}
         */
        rowDef => {
            /** @type {?} */
            const cachedRenderRows = (cache && cache.has(rowDef)) ? (/** @type {?} */ (cache.get(rowDef))) : [];
            if (cachedRenderRows.length) {
                /** @type {?} */
                const dataRow = (/** @type {?} */ (cachedRenderRows.shift()));
                dataRow.dataIndex = dataIndex;
                return dataRow;
            }
            else {
                return { data, rowDef, dataIndex };
            }
        }));
    }
    /**
     * Update the map containing the content's column definitions.
     * @private
     * @return {?}
     */
    _cacheColumnDefs() {
        this._columnDefsByName.clear();
        /** @type {?} */
        const columnDefs = mergeArrayAndSet(this._getOwnDefs(this._contentColumnDefs), this._customColumnDefs);
        columnDefs.forEach((/**
         * @param {?} columnDef
         * @return {?}
         */
        columnDef => {
            // if (this._columnDefsByName.has(columnDef.name)) {
            //   throw getTableDuplicateColumnNameError(columnDef.name);
            // }
            this._columnDefsByName.set(columnDef.name, columnDef);
        }));
    }
    /**
     * Set up a subscription for the data provided by the data source.
     * @private
     * @return {?}
     */
    _observeRenderChanges() {
        // If no data source has been set, there is nothing to observe for changes.
        if (!this.dataSource) {
            return;
        }
        /** @type {?} */
        let dataStream;
        if (isDataSource(this.dataSource)) {
            dataStream = this.dataSource.connect(this);
        }
        else if (isObservable(this.dataSource)) {
            dataStream = this.dataSource;
        }
        else if (Array.isArray(this.dataSource)) {
            dataStream = of(this.dataSource);
        }
        if (dataStream === undefined) {
            throw getTableUnknownDataSourceError();
        }
        this._renderChangeSubscription = dataStream.pipe(takeUntil(this._onDestroy)).subscribe((/**
         * @param {?} data
         * @return {?}
         */
        data => {
            this._data = data || [];
            this.renderHeaders();
            this.renderRows();
        }));
    }
    /**
     * Create the embedded view for the data row template and place it in the correct index location
     * within the data row view container.
     * @private
     * @param {?} renderRow
     * @param {?} renderIndex
     * @return {?}
     */
    _insertRow(renderRow, renderIndex) {
        /** @type {?} */
        const context = { $implicit: renderRow.data };
        this._renderRow(this._rowOutlet, renderRow, renderIndex, context);
    }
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
    _renderRow(outlet, renderRow, index, context = {}) {
        // TODO(andrewseguin): enforce that one outlet was instantiated from createEmbeddedView
        /** @type {?} */
        const factory = this.resolver.resolveComponentFactory(DxcRowComponent);
        outlet.viewContainer.createComponent(factory, index);
        //outlet.viewContainer.createEmbeddedView(this.cdkRow.template, context, index);
        for (let cellTemplate of this._getCellTemplates(renderRow)) {
            if (DxcCellOutlet.mostRecentCellOutlet) {
                DxcCellOutlet.mostRecentCellOutlet._viewContainer.createEmbeddedView(cellTemplate, context);
            }
        }
        this._changeDetectorRef.markForCheck();
    }
    /**
     * Updates the index-related context for each row to reflect any changes in the index of the rows,
     * e.g. first/last/even/odd.
     * @private
     * @return {?}
     */
    _updateRowIndexContext() {
        /** @type {?} */
        const viewContainer = this._rowOutlet.viewContainer;
        for (let renderIndex = 0, count = viewContainer.length; renderIndex < count; renderIndex++) {
            /** @type {?} */
            const viewRef = (/** @type {?} */ (viewContainer.get(renderIndex)));
            /** @type {?} */
            const context = (/** @type {?} */ (viewRef.context));
            context.count = count;
            context.first = renderIndex === 0;
            context.last = renderIndex === count - 1;
            context.even = renderIndex % 2 === 0;
            context.odd = !context.even;
            context.index = this._renderRows[renderIndex].dataIndex;
        }
    }
    /**
     * Gets the column definitions for the provided row def.
     * @private
     * @param {?} rowDef
     * @return {?}
     */
    _getCellTemplates(rowDef) {
        if (!rowDef || !this.displayedColumns) {
            return [];
        }
        return Array.from(this.displayedColumns, (/**
         * @param {?} columnId
         * @return {?}
         */
        columnId => {
            /** @type {?} */
            const column = this._columnDefsByName.get(columnId);
            return column.cell.template;
        }));
    }
    /**
     * Adds native table sections (e.g. tbody) and moves the row outlets into them.
     * @private
     * @return {?}
     */
    _applyNativeTableSections() {
        /** @type {?} */
        const documentFragment = this._document.createDocumentFragment();
        /** @type {?} */
        const sections = [
            // {tag: 'thead', outlet: this._headerRowOutlet},
            { tag: 'tbody', outlet: this._rowOutlet }
        ];
        for (const section of sections) {
            /** @type {?} */
            const element = this._document.createElement(section.tag);
            element.setAttribute('role', 'rowgroup');
            element.appendChild(section.outlet.elementRef.nativeElement);
            documentFragment.appendChild(element);
        }
        // Use a DocumentFragment so we don't hit the DOM on each iteration.
        this._elementRef.nativeElement.appendChild(documentFragment);
    }
    /**
     * Filters definitions that belong to this table from a QueryList.
     * @private
     * @template I
     * @param {?} items
     * @return {?}
     */
    _getOwnDefs(items) {
        return items.filter((/**
         * @param {?} item
         * @return {?}
         */
        item => !item._table || item._table === this));
    }
    /**
     * Calculate pagination for the data displayed in the table after click event
     * @param {?} page
     * @param {?} operation
     * @return {?}
     */
    navigate(page, operation) {
        this.page = page;
        this.paginationService.calculatePagination(this.page, this.itemsPerPage, (/**
         * @param {?} parameters
         * @return {?}
         */
        (parameters) => {
            this.collectionData.next(this.collectionResource.slice(parameters.start, parameters.end));
        }));
    }
    /**
     * Set to default others header's states if they are different to default state ("up" or "down").
     * @param {?} actualIdHeader
     * @return {?}
     */
    removeOtherSorts(actualIdHeader) {
        this._allOrderingRefs.forEach((/**
         * @param {?} element
         * @return {?}
         */
        element => {
            /** @type {?} */
            let nativeElement = element.elementRef.nativeElement;
            if (actualIdHeader != nativeElement.id) {
                /** @type {?} */
                let stateElement = nativeElement.getAttribute("state");
                if (stateElement === "up" || stateElement === "down") {
                    this.sortService.removeOtherSortings(nativeElement.id);
                }
            }
        }));
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.setDefaultStateHeaders();
    }
    /**
     * Set to default all headers that are sortable.
     * @return {?}
     */
    setDefaultStateHeaders() {
        this._allOrderingRefs.forEach((/**
         * @param {?} element
         * @return {?}
         */
        element => {
            /** @type {?} */
            let id = element.elementRef.nativeElement.id;
            /** @type {?} */
            let columnName = id.split("-")[1];
            this.sortService.mapStatesHeaders.set(columnName, "default");
        }));
    }
    /**
     * Register all ordering directives references.
     * @param {?} ref
     * @return {?}
     */
    registerOrderingRef(ref) {
        this._allOrderingRefs.push(ref);
    }
    /**
     * Sort row elements from given column depending on given state.
     * @param {?} columnName
     * @param {?} state
     * @return {?}
     */
    sortCells(columnName, state) {
        /** @type {?} */
        let start = this.paginationService.getCurrentStart();
        /** @type {?} */
        let end = this.paginationService.getCurrentEnd();
        /** @type {?} */
        let list;
        if (state === "up") {
            list = this.ascSort(columnName, start, end);
        }
        else if (state === "down") {
            list = this.descSort(columnName, start, end);
        }
        this.collectionData.next(list);
    }
    /**
     * Sort row elements by ascendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    ascSort(columnName, start, end) {
        return this.sortService.getSortedList(this.collectionResource, columnName, 'asc').slice(start, end);
    }
    /**
     * Sort row elements by descendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    descSort(columnName, start, end) {
        return this.sortService.getSortedList(this.collectionResource, columnName, 'desc').slice(start, end);
    }
    /**
     * Change icon to up icon
     * @param {?} el
     * @return {?}
     */
    changeAscIcon(el) {
        this.sortService.setAscIconSort(el);
    }
    /**
     * Change icon to down icon
     * @param {?} el
     * @return {?}
     */
    changeDescIcon(el) {
        this.sortService.setDescIconSort(el);
    }
    /**
     * Change icon to default icon
     * @param {?} el
     * @return {?}
     */
    changeDefaultIcon(el) {
        this.sortService.setDefaultIconSort(el);
    }
    /**
     * Return map with header's states
     * @return {?}
     */
    getMapStateHeaders() {
        return this.sortService.mapStatesHeaders;
    }
    //It is needed to give a unique id to the resultset table
    /**
     * @return {?}
     */
    setClassName() {
        this.className = Math.round(Math.random() * 100000000000);
        /** @type {?} */
        let element = document.getElementsByClassName(this.className)[0];
        while (element != undefined) {
            this.className = Math.round(Math.random() * 100000000000);
            element = document.getElementsByClassName(this.className)[0];
        }
    }
}
DxcResultTable.decorators = [
    { type: Component, args: [{
                selector: 'dxc-resultset-table, table[dxc-resultset-table]',
                exportAs: 'dxcResultsetTable',
                template: CDK_TABLE_TEMPLATE,
                encapsulation: ViewEncapsulation.None,
                // The "OnPush" status for the `MatTable` component is effectively a noop, so we are removing it.
                // The view for `MatTable` consists entirely of templates declared in other views. As they are
                // declared elsewhere, they are checked when their declaration points are checked.
                // tslint:disable-next-line:validate-decorators
                changeDetection: ChangeDetectionStrategy.Default,
                providers: [{ provide: DXC_RESULTSET_TABLE, useExisting: DxcResultTable },
                    PaginationService, SortService]
            }] }
];
/** @nocollapse */
DxcResultTable.ctorParameters = () => [
    { type: IterableDiffers },
    { type: ChangeDetectorRef },
    { type: ElementRef },
    { type: String, decorators: [{ type: Attribute, args: ['role',] }] },
    { type: Directionality, decorators: [{ type: Optional }] },
    { type: undefined, decorators: [{ type: Inject, args: [DOCUMENT,] }] },
    { type: ComponentFactoryResolver },
    { type: PaginationService },
    { type: SortService }
];
DxcResultTable.propDecorators = {
    itemsPerPage: [{ type: Input }],
    collectionResource: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    trackBy: [{ type: Input }],
    _headerOutlet: [{ type: ViewChild, args: [HeaderOutlet, { static: true },] }],
    _rowOutlet: [{ type: ViewChild, args: [DataRowOutlet, { static: true },] }],
    _contentColumnDefs: [{ type: ContentChildren, args: [DxcColumnDef, { descendants: true },] }]
};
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
class TableDataSource extends DataSource {
    /**
     * @param {?} items
     */
    constructor(items) {
        super();
        /**
         * Stream of data that is provided to the table.
         */
        this.data = new BehaviorSubject([]);
        this.data = items;
    }
    /**
     * @return {?}
     */
    getData() {
        return this.data;
    }
    /**
     * Connect function called by the table to retrieve one stream containing the data to render.
     * @return {?}
     */
    connect() {
        return this.data;
    }
    /**
     * @return {?}
     */
    disconnect() { }
}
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
class Ordering {
    /**
     * @param {?} elementRef
     * @param {?} viewContainerRef
     * @param {?} parent
     */
    constructor(elementRef, viewContainerRef, parent) {
        this.elementRef = elementRef;
        this.viewContainerRef = viewContainerRef;
        if (parent) {
            this.parent = parent;
            //Register directive in the parent
            parent.registerOrderingRef(this);
        }
    }
    //Click event to change states and icons
    /**
     * @return {?}
     */
    click() {
        if (this.ordering === "true") {
            /** @type {?} */
            let idHeader = this.elementRef.nativeElement.id;
            //Example: header-user
            /** @type {?} */
            let columnName = idHeader.split("-")[1];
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
            let divHeader = document.getElementById(idHeader);
            divHeader.setAttribute("state", this.state);
            this.parent.removeOtherSorts(idHeader); //Remove all header's state different from default state.
            this.parent.sortCells(columnName, this.state); //Sort all data
            this.parent.navigate(1, 'first'); //Navegate to first page from paginator
        }
    }
}
Ordering.decorators = [
    { type: Directive, args: [{ selector: '[ordering]' },] }
];
/** @nocollapse */
Ordering.ctorParameters = () => [
    { type: ElementRef },
    { type: ViewContainerRef },
    { type: DxcResultTable, decorators: [{ type: Optional }] }
];
Ordering.propDecorators = {
    ordering: [{ type: Input, args: ['ordering',] }],
    click: [{ type: HostListener, args: ['click',] }]
};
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
const DECLARATIONS = [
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
const EXPORTED_DECLARATIONS = [
    DxcResultTable,
    DxcCellDef,
    DxcColumnDef,
    Ordering
];
class DxcResultsetTableModule {
}
DxcResultsetTableModule.decorators = [
    { type: NgModule, args: [{
                exports: [
                    EXPORTED_DECLARATIONS
                ],
                imports: [
                    FormsModule,
                    CommonModule,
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

/**
 * @fileoverview added by tsickle
 * Generated from: public-api.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

/**
 * @fileoverview added by tsickle
 * Generated from: dxc-ngx-cdk.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */

export { BaseRowDef, CDK_ROW_TEMPLATE, CDK_TABLE_TEMPLATE, DXCAlertModule, DXCDialogModule, DXCDropdownModule, DXCFooterModule, DXCHeaderModule, DXCInputTextModule, DXCSelectModule, DXCToggleModule, DXCUploadModule, DataRowOutlet, DxcAccordionComponent, DxcAccordionModule, DxcAlertComponent, DxcBoxComponent, DxcBoxModule, DxcButtonComponent, DxcButtonModule, DxcCardComponent, DxcCardModule, DxcCellDef, DxcCellOutlet, DxcCheckboxComponent, DxcCheckboxModule, DxcColumnDef, DxcDateComponent, DxcDateModule, DxcDialogComponent, DxcDropdownComponent, DxcFooterComponent, DxcHeaderComponent, DxcHeaderRowComponent, DxcHeadingComponent, DxcHeadingModule, DxcLinkComponent, DxcLinkModule, DxcPaginatorComponent, DxcPaginatorModule, DxcProgressbarComponent, DxcProgressbarModule, DxcRadioComponent, DxcRadioModule, DxcResultTable, DxcResultsetTableModule, DxcRowComponent, DxcRowDef, DxcSelectComponent, DxcSideNavModule, DxcSidenavComponent, DxcSidenavContentComponent, DxcSidenavMenuComponent, DxcSliderComponent, DxcSliderModule, DxcSpinnerComponent, DxcSpinnerModule, DxcSwitchComponent, DxcSwitchModule, DxcTabbedSectionComponent, DxcTabbedSectionModule, DxcTableComponent, DxcTableModule, DxcTabsComponent, DxcTabsModule, DxcTagComponent, DxcTagModule, DxcTextInputComponent, DxcToggleComponent, DxcUploadComponent, DxcWizardComponent, DxcWizardModule, HeaderOutlet, ScrollSpyModule, TableDataSource, ThemeModule, ThemeService, ScrollSpyDirective as ɵa, ThemeDirective as ɵb, CssUtils as ɵc, NumberDirective as ɵd, DxcTabComponent as ɵe, DxcDragAndDropComponent as ɵf, DxcFilePreviewComponent as ɵg, DxcFilesPreviewComponent as ɵh, DxcUploadButtonsComponent as ɵi, DxcFilesToUploadComponent as ɵj, DxcTransactionsComponent as ɵk, DxcTransactionComponent as ɵl, DxcStepComponent as ɵm, DXC_RESULTSET_TABLE as ɵn, PaginationService as ɵo, SortService as ɵp, Ordering as ɵq };
//# sourceMappingURL=dxc-ngx-cdk.js.map
