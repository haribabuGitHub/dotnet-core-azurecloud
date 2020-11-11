/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/text-editor/text-editor.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { CssUtils } from './../../scss/utils';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
export class TextEditorComponent {
    constructor() {
        this.id = '';
        this.result = '';
        this.disabled = false;
        this.resultChange = new EventEmitter();
        this.onChange = new EventEmitter();
        this.froalaOptions = {
            charCounterCount: true,
            autofocus: true,
            tabSpaces: false,
            attribution: false,
            height: '265',
            key: 'mPD4tE1C1E1G2I2B1sGXd1WWTDSGXYOUKh1KINLb1OG1g1H-8D1B3D3C1E6D1G2B4D4A3==',
            htmlAllowedTags: ['font', 'a', 'abbr', "address",
                "area", "article", "aside", "audio", "b", "base",
                "bdi", "bdo", "blockquote", "br", "button", "canvas",
                "caption", "cite", "code", "col", "colgroup", "datalist", "dd", "del", "details", "dfn", "dialog", "div", "dl", "dt", "em", "embed", "fieldset", "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header", "hgroup", "hr", "i", "iframe", "img", "input", "ins", "kbd", "keygen", "label", "legend", "li", "link", "main", "map", "mark", "menu", "menuitem", "meter", "nav", "noscript", "object", "ol", "optgroup", "option", "output", "p", "param", "pre", "progress", "queue", "rp", "rt", "ruby", "s", "samp", "script", "style", "section", "select", "small", "source", "span", "strike", "strong", "sub", "summary", "sup", "table", "tbody", "td", "textarea", "tfoot", "th", "thead", "time", "tr", "track", "u", "ul", "var", "video", "wbr"],
            htmlAllowedAttrs: ["face", "style", "class", "data", "dir", "accept", "accept-charset", "accesskey", "action", "align", "allowfullscreen", "allowtransparency", "alt", "async", "autocomplete", "autofocus", "autoplay", "autosave", "background", "bgcolor", "border", "charset", "cellpadding", "cellspacing", "checked", "cite", "color", "cols", "colspan", "content", "contenteditable", "contextmenu", "controls", "coords", "datetime", "default", "defer", "dirname", "disabled", "download", "draggable", "dropzone", "enctype", "for", "form", "formaction", "frameborder", "headers", "height", "hidden", "high", "href", "hreflang", "http-equiv", "icon", "id", "ismap", "itemprop", "keytype", "kind", "label", "lang", "language", "list", "loop", "low", "max", "maxlength", "media", "method", "min", "mozallowfullscreen", "multiple", "muted", "name", "novalidate", "open", "optimum", "pattern", "ping", "placeholder", "playsinline", "poster", "preload", "pubdate", "radiogroup", "readonly", "rel", "required", "reversed", "rows", "rowspan", "sandbox", "scope", "scoped", "scrolling", "seamless", "selected", "shape", "size", "sizes", "span", "src", "srcdoc", "srclang", "srcset", "start", "step", "summary", "spellcheck", "tabindex", "target", "title", "type", "translate", "usemap", "value", "valign", "webkitallowfullscreen", "width", "wrap"],
            pasteDeniedAttrs: ["id"],
            events: {
                contentChanged: (/**
                 * @param {?} e
                 * @param {?} editor
                 * @return {?}
                 */
                (e, editor) => {
                    setTimeout((/**
                     * @return {?}
                     */
                    () => {
                        this.onChanges(this.result);
                    }));
                }),
                'froalaEditor.html.set': (/**
                 * @return {?}
                 */
                function () { }),
                'froalaEditor.paste.after': (/**
                 * @return {?}
                 */
                function () { }),
                'froalaEditor.paste.beforeCleanup': (/**
                 * @param {?} e
                 * @param {?} editor
                 * @param {?} clipboard_html
                 * @return {?}
                 */
                function (e, editor, clipboard_html) {
                })
            },
        };
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.resultChange.emit(value);
            this.onChangeRegister(value);
            this.onChange.emit(value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.result = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
}
TextEditorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-text-editor',
                template: "<div tabindex=\"0\" [froalaEditor]=\"froalaOptions\" [(froalaModel)]=\"result\"></div>\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TextEditorComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
TextEditorComponent.ctorParameters = () => [];
TextEditorComponent.propDecorators = {
    id: [{ type: Input }],
    result: [{ type: Input }],
    disabled: [{ type: Input }],
    resultChange: [{ type: Output }],
    onChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    TextEditorComponent.prototype.id;
    /** @type {?} */
    TextEditorComponent.prototype.result;
    /** @type {?} */
    TextEditorComponent.prototype.disabled;
    /** @type {?} */
    TextEditorComponent.prototype.resultChange;
    /** @type {?} */
    TextEditorComponent.prototype.onChange;
    /** @type {?} */
    TextEditorComponent.prototype.froalaOptions;
    /** @type {?} */
    TextEditorComponent.prototype.onTouched;
    /** @type {?} */
    TextEditorComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextEditorComponent.prototype.onChanges;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dC1lZGl0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0LWVkaXRvci90ZXh0LWVkaXRvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sb0JBQW9CLENBQUM7QUFDOUMsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFVLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBWTNGLE1BQU0sT0FBTyxtQkFBbUI7SUFpQzlCO1FBaENTLE9BQUUsR0FBRyxFQUFFLENBQUM7UUFDUixXQUFNLEdBQUcsRUFBRSxDQUFDO1FBQ1osYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixpQkFBWSxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFDMUMsYUFBUSxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFFaEQsa0JBQWEsR0FBRztZQUNkLGdCQUFnQixFQUFFLElBQUk7WUFDdEIsU0FBUyxFQUFFLElBQUk7WUFDZixTQUFTLEVBQUUsS0FBSztZQUNoQixXQUFXLEVBQUUsS0FBSztZQUNsQixNQUFNLEVBQUUsS0FBSztZQUNiLEdBQUcsRUFBRSx5RUFBeUU7WUFDOUUsZUFBZSxFQUFFLENBQUMsTUFBTSxFQUFFLEdBQUcsRUFBRSxNQUFNLEVBQUUsU0FBUztnQkFDOUMsTUFBTSxFQUFFLFNBQVMsRUFBRSxPQUFPLEVBQUUsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNO2dCQUNoRCxLQUFLLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLFFBQVE7Z0JBQ3BELFNBQVMsRUFBRSxNQUFNLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsVUFBVSxFQUFFLElBQUksRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxRQUFRLEVBQUUsS0FBSyxFQUFFLElBQUksRUFBRSxJQUFJLEVBQUUsSUFBSSxFQUFFLE9BQU8sRUFBRSxVQUFVLEVBQUUsWUFBWSxFQUFFLFFBQVEsRUFBRSxRQUFRLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRSxJQUFJLEVBQUUsSUFBSSxFQUFFLElBQUksRUFBRSxJQUFJLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxRQUFRLEVBQUUsSUFBSSxFQUFFLEdBQUcsRUFBRSxRQUFRLEVBQUUsS0FBSyxFQUFFLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFFLFFBQVEsRUFBRSxPQUFPLEVBQUUsUUFBUSxFQUFFLElBQUksRUFBRSxNQUFNLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRSxNQUFNLEVBQUUsTUFBTSxFQUFFLFVBQVUsRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLFVBQVUsRUFBRSxRQUFRLEVBQUUsSUFBSSxFQUFFLFVBQVUsRUFBRSxRQUFRLEVBQUUsUUFBUSxFQUFFLEdBQUcsRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLFVBQVUsRUFBRSxPQUFPLEVBQUUsSUFBSSxFQUFFLElBQUksRUFBRSxNQUFNLEVBQUUsR0FBRyxFQUFFLE1BQU0sRUFBRSxRQUFRLEVBQUUsT0FBTyxFQUFFLFNBQVMsRUFBRSxRQUFRLEVBQUUsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLEVBQUUsUUFBUSxFQUFFLFFBQVEsRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxPQUFPLEVBQUUsT0FBTyxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLElBQUksRUFBRSxPQUFPLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRSxPQUFPLEVBQUUsR0FBRyxFQUFFLElBQUksRUFBRSxLQUFLLEVBQUUsT0FBTyxFQUFFLEtBQUssQ0FBQztZQUN6dkIsZ0JBQWdCLEVBQUUsQ0FBQyxNQUFNLEVBQUUsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFLFFBQVEsRUFBRSxnQkFBZ0IsRUFBRSxXQUFXLEVBQUUsUUFBUSxFQUFFLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxtQkFBbUIsRUFBRSxLQUFLLEVBQUUsT0FBTyxFQUFFLGNBQWMsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFFLFFBQVEsRUFBRSxTQUFTLEVBQUUsYUFBYSxFQUFFLGFBQWEsRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsU0FBUyxFQUFFLFNBQVMsRUFBRSxpQkFBaUIsRUFBRSxhQUFhLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUFFLE9BQU8sRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxhQUFhLEVBQUUsU0FBUyxFQUFFLFFBQVEsRUFBRSxRQUFRLEVBQUUsTUFBTSxFQUFFLE1BQU0sRUFBRSxVQUFVLEVBQUUsWUFBWSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUUsT0FBTyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxXQUFXLEVBQUUsT0FBTyxFQUFFLFFBQVEsRUFBRSxLQUFLLEVBQUUsb0JBQW9CLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sRUFBRSxTQUFTLEVBQUUsU0FBUyxFQUFFLE1BQU0sRUFBRSxhQUFhLEVBQUUsYUFBYSxFQUFFLFFBQVEsRUFBRSxTQUFTLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsS0FBSyxFQUFFLFVBQVUsRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFNBQVMsRUFBRSxTQUFTLEVBQUUsT0FBTyxFQUFFLFFBQVEsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBRSxPQUFPLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFLFFBQVEsRUFBRSxTQUFTLEVBQUUsUUFBUSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsV0FBVyxFQUFFLFFBQVEsRUFBRSxPQUFPLEVBQUUsUUFBUSxFQUFFLHVCQUF1QixFQUFFLE9BQU8sRUFBRSxNQUFNLENBQUM7WUFDdnpDLGdCQUFnQixFQUFFLENBQUMsSUFBSSxDQUFDO1lBQ3hCLE1BQU0sRUFBRTtnQkFDTixjQUFjOzs7OztnQkFBRSxDQUFDLENBQU0sRUFBRSxNQUFXLEVBQUUsRUFBRTtvQkFDdEMsVUFBVTs7O29CQUFDLEdBQUcsRUFBRTt3QkFDZCxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztvQkFDOUIsQ0FBQyxFQUFDLENBQUM7Z0JBQ0wsQ0FBQyxDQUFBO2dCQUNELHVCQUF1Qjs7O2dCQUFFLGNBQWMsQ0FBQyxDQUFBO2dCQUN4QywwQkFBMEI7OztnQkFBRSxjQUFjLENBQUMsQ0FBQTtnQkFDM0Msa0NBQWtDOzs7Ozs7Z0JBQUUsVUFBVSxDQUFDLEVBQUUsTUFBTSxFQUFFLGNBQWM7Z0JBQ3ZFLENBQUMsQ0FBQTthQUNGO1NBQ0YsQ0FBQztRQUdLLGNBQVM7OztRQUFlLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxDQUFDLEdBQUcsRUFBRSxFQUFFLEdBQUcsQ0FBQyxFQUFDO1FBS3ZDLGNBQVM7Ozs7UUFBRyxDQUFDLEtBQUssRUFBRSxFQUFFO1lBQ3BCLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzlCLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUM3QixJQUFJLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUM1QixDQUFDLEVBQUE7SUFYZSxDQUFDOzs7O0lBSWpCLFFBQVE7SUFDUixDQUFDOzs7OztJQVFELFVBQVUsQ0FBQyxHQUFRO1FBQ2pCLElBQUksQ0FBQyxNQUFNLEdBQUcsR0FBRyxDQUFDO0lBQ3BCLENBQUM7Ozs7O0lBRUQsZ0JBQWdCLENBQUMsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsaUJBQWlCLENBQUMsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOzs7OztJQUNELGdCQUFnQixDQUFDLEtBQWM7UUFDN0IsSUFBSSxDQUFDLFFBQVEsR0FBRyxLQUFLLENBQUM7SUFDeEIsQ0FBQzs7O1lBckVGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsd0JBQXdCO2dCQUNsQyxvR0FBMkM7Z0JBRTNDLFNBQVMsRUFBRSxDQUFDLFFBQVEsRUFBRTt3QkFDcEIsT0FBTyxFQUFFLGlCQUFpQjt3QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozt3QkFBQyxHQUFHLEVBQUUsQ0FBQyxtQkFBbUIsRUFBQzt3QkFDbEQsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQzs7YUFDSDs7Ozs7aUJBRUUsS0FBSztxQkFDTCxLQUFLO3VCQUNMLEtBQUs7MkJBQ0wsTUFBTTt1QkFDTixNQUFNOzs7O0lBSlAsaUNBQWlCOztJQUNqQixxQ0FBcUI7O0lBQ3JCLHVDQUEwQjs7SUFDMUIsMkNBQW9EOztJQUNwRCx1Q0FBZ0Q7O0lBRWhELDRDQXdCRTs7SUFHRix3Q0FBeUM7O0lBQ3pDLCtDQUF1Qzs7SUFLdkMsd0NBSUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4vLi4vLi4vc2Nzcy91dGlscyc7XG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XG5pbXBvcnQgeyBDb21wb25lbnQsIElucHV0LCBPbkluaXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdGV4dC1lZGl0b3InLFxuICB0ZW1wbGF0ZVVybDogJy4vdGV4dC1lZGl0b3IuY29tcG9uZW50Lmh0bWwnLFxuICBzdHlsZVVybHM6IFsnLi90ZXh0LWVkaXRvci5jb21wb25lbnQuc2NzcyddLFxuICBwcm92aWRlcnM6IFtDc3NVdGlscywge1xuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRleHRFZGl0b3JDb21wb25lbnQpLFxuICAgIG11bHRpOiB0cnVlXG4gIH1dXG59KVxuZXhwb3J0IGNsYXNzIFRleHRFZGl0b3JDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcbiAgQElucHV0KCkgaWQgPSAnJztcbiAgQElucHV0KCkgcmVzdWx0ID0gJyc7XG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XG4gIEBPdXRwdXQoKSByZXN1bHRDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcbiAgQE91dHB1dCgpIG9uQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XG5cbiAgZnJvYWxhT3B0aW9ucyA9IHtcbiAgICBjaGFyQ291bnRlckNvdW50OiB0cnVlLFxuICAgIGF1dG9mb2N1czogdHJ1ZSxcbiAgICB0YWJTcGFjZXM6IGZhbHNlLFxuICAgIGF0dHJpYnV0aW9uOiBmYWxzZSxcbiAgICBoZWlnaHQ6ICcyNjUnLFxuICAgIGtleTogJ21QRDR0RTFDMUUxRzJJMkIxc0dYZDFXV1REU0dYWU9VS2gxS0lOTGIxT0cxZzFILThEMUIzRDNDMUU2RDFHMkI0RDRBMz09JyxcbiAgICBodG1sQWxsb3dlZFRhZ3M6IFsnZm9udCcsICdhJywgJ2FiYnInLCBcImFkZHJlc3NcIixcbiAgICAgIFwiYXJlYVwiLCBcImFydGljbGVcIiwgXCJhc2lkZVwiLCBcImF1ZGlvXCIsIFwiYlwiLCBcImJhc2VcIixcbiAgICAgIFwiYmRpXCIsIFwiYmRvXCIsIFwiYmxvY2txdW90ZVwiLCBcImJyXCIsIFwiYnV0dG9uXCIsIFwiY2FudmFzXCIsXG4gICAgICBcImNhcHRpb25cIiwgXCJjaXRlXCIsIFwiY29kZVwiLCBcImNvbFwiLCBcImNvbGdyb3VwXCIsIFwiZGF0YWxpc3RcIiwgXCJkZFwiLCBcImRlbFwiLCBcImRldGFpbHNcIiwgXCJkZm5cIiwgXCJkaWFsb2dcIiwgXCJkaXZcIiwgXCJkbFwiLCBcImR0XCIsIFwiZW1cIiwgXCJlbWJlZFwiLCBcImZpZWxkc2V0XCIsIFwiZmlnY2FwdGlvblwiLCBcImZpZ3VyZVwiLCBcImZvb3RlclwiLCBcImZvcm1cIiwgXCJoMVwiLCBcImgyXCIsIFwiaDNcIiwgXCJoNFwiLCBcImg1XCIsIFwiaDZcIiwgXCJoZWFkZXJcIiwgXCJoZ3JvdXBcIiwgXCJoclwiLCBcImlcIiwgXCJpZnJhbWVcIiwgXCJpbWdcIiwgXCJpbnB1dFwiLCBcImluc1wiLCBcImtiZFwiLCBcImtleWdlblwiLCBcImxhYmVsXCIsIFwibGVnZW5kXCIsIFwibGlcIiwgXCJsaW5rXCIsIFwibWFpblwiLCBcIm1hcFwiLCBcIm1hcmtcIiwgXCJtZW51XCIsIFwibWVudWl0ZW1cIiwgXCJtZXRlclwiLCBcIm5hdlwiLCBcIm5vc2NyaXB0XCIsIFwib2JqZWN0XCIsIFwib2xcIiwgXCJvcHRncm91cFwiLCBcIm9wdGlvblwiLCBcIm91dHB1dFwiLCBcInBcIiwgXCJwYXJhbVwiLCBcInByZVwiLCBcInByb2dyZXNzXCIsIFwicXVldWVcIiwgXCJycFwiLCBcInJ0XCIsIFwicnVieVwiLCBcInNcIiwgXCJzYW1wXCIsIFwic2NyaXB0XCIsIFwic3R5bGVcIiwgXCJzZWN0aW9uXCIsIFwic2VsZWN0XCIsIFwic21hbGxcIiwgXCJzb3VyY2VcIiwgXCJzcGFuXCIsIFwic3RyaWtlXCIsIFwic3Ryb25nXCIsIFwic3ViXCIsIFwic3VtbWFyeVwiLCBcInN1cFwiLCBcInRhYmxlXCIsIFwidGJvZHlcIiwgXCJ0ZFwiLCBcInRleHRhcmVhXCIsIFwidGZvb3RcIiwgXCJ0aFwiLCBcInRoZWFkXCIsIFwidGltZVwiLCBcInRyXCIsIFwidHJhY2tcIiwgXCJ1XCIsIFwidWxcIiwgXCJ2YXJcIiwgXCJ2aWRlb1wiLCBcIndiclwiXSxcbiAgICBodG1sQWxsb3dlZEF0dHJzOiBbXCJmYWNlXCIsIFwic3R5bGVcIiwgXCJjbGFzc1wiLCBcImRhdGFcIiwgXCJkaXJcIiwgXCJhY2NlcHRcIiwgXCJhY2NlcHQtY2hhcnNldFwiLCBcImFjY2Vzc2tleVwiLCBcImFjdGlvblwiLCBcImFsaWduXCIsIFwiYWxsb3dmdWxsc2NyZWVuXCIsIFwiYWxsb3d0cmFuc3BhcmVuY3lcIiwgXCJhbHRcIiwgXCJhc3luY1wiLCBcImF1dG9jb21wbGV0ZVwiLCBcImF1dG9mb2N1c1wiLCBcImF1dG9wbGF5XCIsIFwiYXV0b3NhdmVcIiwgXCJiYWNrZ3JvdW5kXCIsIFwiYmdjb2xvclwiLCBcImJvcmRlclwiLCBcImNoYXJzZXRcIiwgXCJjZWxscGFkZGluZ1wiLCBcImNlbGxzcGFjaW5nXCIsIFwiY2hlY2tlZFwiLCBcImNpdGVcIiwgXCJjb2xvclwiLCBcImNvbHNcIiwgXCJjb2xzcGFuXCIsIFwiY29udGVudFwiLCBcImNvbnRlbnRlZGl0YWJsZVwiLCBcImNvbnRleHRtZW51XCIsIFwiY29udHJvbHNcIiwgXCJjb29yZHNcIiwgXCJkYXRldGltZVwiLCBcImRlZmF1bHRcIiwgXCJkZWZlclwiLCBcImRpcm5hbWVcIiwgXCJkaXNhYmxlZFwiLCBcImRvd25sb2FkXCIsIFwiZHJhZ2dhYmxlXCIsIFwiZHJvcHpvbmVcIiwgXCJlbmN0eXBlXCIsIFwiZm9yXCIsIFwiZm9ybVwiLCBcImZvcm1hY3Rpb25cIiwgXCJmcmFtZWJvcmRlclwiLCBcImhlYWRlcnNcIiwgXCJoZWlnaHRcIiwgXCJoaWRkZW5cIiwgXCJoaWdoXCIsIFwiaHJlZlwiLCBcImhyZWZsYW5nXCIsIFwiaHR0cC1lcXVpdlwiLCBcImljb25cIiwgXCJpZFwiLCBcImlzbWFwXCIsIFwiaXRlbXByb3BcIiwgXCJrZXl0eXBlXCIsIFwia2luZFwiLCBcImxhYmVsXCIsIFwibGFuZ1wiLCBcImxhbmd1YWdlXCIsIFwibGlzdFwiLCBcImxvb3BcIiwgXCJsb3dcIiwgXCJtYXhcIiwgXCJtYXhsZW5ndGhcIiwgXCJtZWRpYVwiLCBcIm1ldGhvZFwiLCBcIm1pblwiLCBcIm1vemFsbG93ZnVsbHNjcmVlblwiLCBcIm11bHRpcGxlXCIsIFwibXV0ZWRcIiwgXCJuYW1lXCIsIFwibm92YWxpZGF0ZVwiLCBcIm9wZW5cIiwgXCJvcHRpbXVtXCIsIFwicGF0dGVyblwiLCBcInBpbmdcIiwgXCJwbGFjZWhvbGRlclwiLCBcInBsYXlzaW5saW5lXCIsIFwicG9zdGVyXCIsIFwicHJlbG9hZFwiLCBcInB1YmRhdGVcIiwgXCJyYWRpb2dyb3VwXCIsIFwicmVhZG9ubHlcIiwgXCJyZWxcIiwgXCJyZXF1aXJlZFwiLCBcInJldmVyc2VkXCIsIFwicm93c1wiLCBcInJvd3NwYW5cIiwgXCJzYW5kYm94XCIsIFwic2NvcGVcIiwgXCJzY29wZWRcIiwgXCJzY3JvbGxpbmdcIiwgXCJzZWFtbGVzc1wiLCBcInNlbGVjdGVkXCIsIFwic2hhcGVcIiwgXCJzaXplXCIsIFwic2l6ZXNcIiwgXCJzcGFuXCIsIFwic3JjXCIsIFwic3JjZG9jXCIsIFwic3JjbGFuZ1wiLCBcInNyY3NldFwiLCBcInN0YXJ0XCIsIFwic3RlcFwiLCBcInN1bW1hcnlcIiwgXCJzcGVsbGNoZWNrXCIsIFwidGFiaW5kZXhcIiwgXCJ0YXJnZXRcIiwgXCJ0aXRsZVwiLCBcInR5cGVcIiwgXCJ0cmFuc2xhdGVcIiwgXCJ1c2VtYXBcIiwgXCJ2YWx1ZVwiLCBcInZhbGlnblwiLCBcIndlYmtpdGFsbG93ZnVsbHNjcmVlblwiLCBcIndpZHRoXCIsIFwid3JhcFwiXSxcbiAgICBwYXN0ZURlbmllZEF0dHJzOiBbXCJpZFwiXSxcbiAgICBldmVudHM6IHtcbiAgICAgIGNvbnRlbnRDaGFuZ2VkOiAoZTogYW55LCBlZGl0b3I6IGFueSkgPT4ge1xuICAgICAgICBzZXRUaW1lb3V0KCgpID0+IHtcbiAgICAgICAgICB0aGlzLm9uQ2hhbmdlcyh0aGlzLnJlc3VsdCk7XG4gICAgICAgIH0pO1xuICAgICAgfSxcbiAgICAgICdmcm9hbGFFZGl0b3IuaHRtbC5zZXQnOiBmdW5jdGlvbiAoKSB7IH0sXG4gICAgICAnZnJvYWxhRWRpdG9yLnBhc3RlLmFmdGVyJzogZnVuY3Rpb24gKCkgeyB9LFxuICAgICAgJ2Zyb2FsYUVkaXRvci5wYXN0ZS5iZWZvcmVDbGVhbnVwJzogZnVuY3Rpb24gKGUsIGVkaXRvciwgY2xpcGJvYXJkX2h0bWwpIHtcbiAgICAgIH1cbiAgICB9LFxuICB9O1xuXG4gIGNvbnN0cnVjdG9yKCkgeyB9XG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xuXG4gIG5nT25Jbml0KCkge1xuICB9XG5cbiAgb25DaGFuZ2VzID0gKHZhbHVlKSA9PiB7XG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh2YWx1ZSk7XG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbHVlKTtcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQodmFsdWUpO1xuICB9XG5cbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xuICAgIHRoaXMucmVzdWx0ID0gdmFsO1xuICB9XG5cbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XG4gIH1cblxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcbiAgfVxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2x2O1xuICB9XG59XG4iXX0=