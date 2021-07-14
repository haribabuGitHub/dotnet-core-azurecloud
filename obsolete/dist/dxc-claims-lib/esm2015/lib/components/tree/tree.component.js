/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { EMethod, EAction } from './../../models/startup/configuration.model';
import { OrgTreeService } from '../../services/org-tree.service';
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
export class TreeComponent {
    /**
     * @param {?} helper
     */
    constructor(helper) {
        this.helper = helper;
        this.errorText = '';
        this.topNode = new Array();
        this.allowMultipleSelection = false;
        this.reload = false;
        this.allowCheckbox = false;
        this.checkboxProperty = {
            three_state: false,
            whole_node: false,
            tie_selection: false
        };
        this.treeDataChange = new EventEmitter();
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        () => { });
    }
    /**
     * @return {?}
     */
    get result() {
        return this.resultValue;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set result(val) {
        this.resultValue = val;
        this.resultChange.emit(this.resultValue);
        this.registerOnChangeFn(this.resultValue);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.populateTree();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (changes.reload !== undefined && (changes.reload.firstChange ||
            (changes.reload.currentValue !== changes.reload.previousValue))) {
            if (this.reload) {
                if (this.allowCheckbox == true)
                    $('#treecontainer').jstree('destroy');
                this.populateTree(null, null, { reload: true });
                this.reload = false;
            }
        }
    }
    /**
     * @private
     * @param {?=} level
     * @param {?=} type
     * @param {?=} config
     * @return {?}
     */
    populateTree(level, type, config) {
        this.helper.getTreeList(this.treeRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            /** @type {?} */
            let topNode = this.topNode;
            topNode[0].children = response.client;
            this.errorText = response.errorText;
            this.treeData = response;
            this.treeDataChange.emit(response);
            this.treeDOM(topNode, config);
            this.action.emit(EAction.ONREADY);
        }));
    }
    /**
     * @param {?} data
     * @param {?} config
     * @return {?}
     */
    treeDOM(data, config) {
        if (config && config.reload) {
            if (!$('#treecontainer').jstree(true)) {
                this.CreateTreeDOM(data);
            }
            else {
                /** @type {?} */
                let self = this;
                $('#treecontainer').jstree(true).settings.core.data = (/**
                 * @param {?} obj
                 * @param {?} cb
                 * @return {?}
                 */
                function (obj, cb) {
                    if (obj.id === '#') {
                        cb.call(this, data);
                        $('#treecontainer').jstree(true)._data.core.state.core.open = [];
                    }
                    else {
                        // this.rghChildNode.parentFuncId = obj.original.id;
                        /** @type {?} */
                        let requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        (childNode) => {
                            cb.call(this, childNode);
                        }));
                    }
                });
                $('#treecontainer').jstree().refresh();
            }
        }
        else {
            this.CreateTreeDOM(data);
        }
    }
    /**
     * @param {?} data
     * @return {?}
     */
    CreateTreeDOM(data) {
        /** @type {?} */
        var self = this;
        $('#treecontainer').jstree({
            core: {
                multiple: this.allowMultipleSelection,
                data: (/**
                 * @param {?} obj
                 * @param {?} cb
                 * @return {?}
                 */
                function (obj, cb) {
                    if (obj.id === '#') {
                        cb.call(this, data);
                    }
                    else {
                        /** @type {?} */
                        let requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        (childNode) => {
                            cb.call(this, childNode);
                        }));
                    }
                })
            },
            themes: {
                theme: 'classic',
                dots: true,
                icons: true
            },
            checkbox: this.getCheckboxProperties(),
            plugins: this.getPlugins(),
            contextmenu: {
                select_node: false,
                items: this.reportMenu
            }
        });
        $('#treecontainer').on('changed.jstree', (/**
         * @param {?} e
         * @param {?} node
         * @return {?}
         */
        (e, node) => {
            if (this.allowCheckbox != true) {
                if (node.action === 'select_node') {
                    this.result = (/** @type {?} */ (node.node.original));
                    this.action.emit(EAction.SELECT);
                }
            }
        }));
        $('#treecontainer').on('click', '.jstree-disabled', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        (e, data) => {
            if (this.allowCheckbox != true) {
                /** @type {?} */
                let nodeModel = new Object();
                /** @type {?} */
                const nodeId = e.currentTarget.id.split('_')[0];
                if (nodeId) {
                    /** @type {?} */
                    const jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
                    if (jstreeDomModel) {
                        nodeModel = jstreeDomModel[nodeId].original;
                    }
                }
                if (nodeModel['id']) {
                    this.result = (/** @type {?} */ (nodeModel));
                    this.action.emit(EAction.SELECT);
                }
            }
        }));
        $('#treecontainer').on('open_node.jstree', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        function (e, data) {
            console.log('event', e);
            console.log('event data', data);
            // orghierarchyService.getTreeDetails().then(function (response) {
            //        data.instance.create_node(data.node, [{ "id": 2, "text": "Child node 1", "children": true },{ "id": 3, "text": "Child node 2" }])
            //     // cb.call(this,
            //     //     ['Root 22', 'Root 2']);
            // })
        }));
        $('#treecontainer').on("check_node.jstree uncheck_node.jstree", (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        (e, data) => {
            if (this.allowMultipleSelection == true) {
                this.result = [];
                /** @type {?} */
                let selectedNodes = $('#treecontainer').jstree(true).get_checked();
                selectedNodes.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                element => {
                    ((/** @type {?} */ (this.result))).push((/** @type {?} */ ($('#treecontainer').jstree(true)._model.data[element].original)));
                }));
            }
            else {
                if (data.node.state.checked)
                    this.result = (/** @type {?} */ (data.node.original));
                else
                    this.result = (/** @type {?} */ ({}));
                this.action.emit(EAction.CHECKED);
            }
        }));
    }
    /**
     * @return {?}
     */
    getPlugins() {
        /** @type {?} */
        let plugins = ['contextmenu', 'themes', 'json_data'];
        if (this.allowCheckbox == true) {
            plugins.push("checkbox");
        }
        return plugins;
    }
    /**
     * @return {?}
     */
    getCheckboxProperties() {
        /** @type {?} */
        let properties = {};
        if (this.allowCheckbox == true && this.checkboxProperty != null && Object.keys(this.checkboxProperty).length > 0) {
            Object.assign(properties, this.checkboxProperty);
        }
        return properties;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.resultValue = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.registerOnChangeFn = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.registerOnTouchFn = fn;
    }
    /**
     * @param {?} node
     * @return {?}
     */
    reportMenu(node) {
        // build your menu depending on node id
        return {
            createItem: {
                label: 'Expand',
                // "action": function (obj) { alert(obj.text()) },
                _class: 'class',
                submenu: {
                    company: {
                        label: 'Comapny',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'CO', text: 'Company', id: 1006, level: 2 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    operation: {
                        label: 'Operation',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'O', text: 'Operation', id: 1007, level: 3 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    region: {
                        label: 'Region',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'R', text: 'Region', id: 1008, level: 4 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    division: {
                        label: 'Division',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'D', text: 'Division', id: 1009, level: 5 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    location: {
                        label: 'Location',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'L', text: 'Location', id: 1010, level: 6 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    facility: {
                        label: 'Facility',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'F', text: 'Facility', id: 1011, level: 7 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    },
                    department: {
                        label: 'Department',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => { this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'DT', text: 'Department', id: 1012, level: 8 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        (node) => {
                            return this.disableNodeLevel(node);
                        })
                    }
                }
            }
        };
    }
    /**
     * @param {?} node
     * @return {?}
     */
    expandTreeNode(node) {
        /** @type {?} */
        let inst = $.jstree.reference(node.reference);
        /** @type {?} */
        let item = inst.get_node(node.reference);
        /** @type {?} */
        let level = node.item.level;
    }
    /**
     * @param {?} node
     * @return {?}
     */
    disableNodeLevel(node) {
        /** @type {?} */
        var inst = $.jstree.reference(node.reference);
        /** @type {?} */
        var item = inst.get_node(node.reference);
        /** @type {?} */
        var level = node.item.level;
    }
}
TreeComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-org-tree',
                template: "<div id=\"treecontainer\" style=\"max-height: calc(100vh - 320px); min-height: 315px; overflow-y: auto;\"></div>",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TreeComponent)),
                        multi: true
                    }],
                styles: [".jstree-node{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none;white-space:nowrap}.jstree-children,.jstree-container-ul{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none}.jstree-anchor{display:inline-block;color:#000;white-space:nowrap;padding:0 4px 0 1px;margin:0;vertical-align:top;text-decoration:none;color:inherit}.jstree-anchor:focus{outline:0}.jstree-anchor:active,.jstree-anchor:hover,.jstree-anchor:link,.jstree-anchor:visited{text-decoration:none;color:inherit}.jstree-anchor>.jstree-themeicon{margin-right:2px}.jstree-anchor>.jstree-themeicon-hidden{display:none}.jstree-icon,.jstree-icon:empty{display:inline-block;text-decoration:none;margin:0;padding:0;vertical-align:top;text-align:center}.jstree-ocl{cursor:pointer}.jstree-leaf>.jstree-ocl{cursor:default}.jstree .jstree-open>.jstree-children{display:block}.jstree .jstree-closed>.jstree-children,.jstree .jstree-leaf>.jstree-children,.jstree-hidden,.jstree-no-icons .jstree-themeicon,.jstree-node.jstree-hidden{display:none}.jstree-rtl .jstree-anchor{padding:0 1px 0 4px}.jstree-rtl .jstree-anchor>.jstree-themeicon{margin-left:2px;margin-right:0}.jstree-rtl .jstree-node{margin-left:0}.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-wholerow-ul{position:relative;display:inline-block;min-width:100%}.jstree-wholerow-ul .jstree-leaf>.jstree-ocl{cursor:pointer}.jstree-wholerow-ul .jstree-anchor,.jstree-wholerow-ul .jstree-icon{position:relative}.jstree-wholerow-ul .jstree-wholerow{width:100%;cursor:pointer;position:absolute;left:0;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none}.jstree-contextmenu .jstree-anchor{-webkit-user-select:none;-webkit-touch-callout:none}.vakata-context{display:none;margin:0;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999}.vakata-context ul{margin:-2.7em 0 0 -4px;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999;list-style:none;left:100%}.vakata-context .vakata-context-right ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context li{list-style:none}.vakata-context li>a{display:block;padding:0 2em;text-decoration:none;width:auto;color:#000;white-space:nowrap;line-height:2.4em;text-shadow:1px 1px 0 #fff;border-radius:1px}.vakata-context li>a:hover{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context li>a:focus{outline:0}.vakata-context li>a>i{text-decoration:none;display:inline-block;width:2.4em;height:2.4em;background:0 0;margin:0 0 0 -2em;vertical-align:top;text-align:center;line-height:2.4em}.vakata-context li>a>i:empty{width:2.4em;line-height:2.4em}.vakata-context li>a .vakata-contextmenu-sep{display:inline-block;width:1px;height:2.4em;background:#fff;margin:0 .5em 0 0;border-left:1px solid #e2e3e3}.vakata-context li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAIORI4JlrqN1oMSnmmZDQUAOw==);background-position:right center;background-repeat:no-repeat}.vakata-context .vakata-context-hover>a{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context .vakata-context-separator>a,.vakata-context .vakata-context-separator>a:hover{background:#fff;border:0;border-top:1px solid #e2e3e3;height:1px;min-height:1px;max-height:1px;padding:0;margin:0 0 0 2.4em;border-left:1px solid #e0e0e0;text-shadow:0 0 0 transparent;box-shadow:0 0 0 transparent;border-radius:0}.vakata-context .vakata-contextmenu-disabled a,.vakata-context .vakata-contextmenu-disabled a:hover{color:silver;background-color:transparent;border:0;box-shadow:0 0 0}.vakata-context .vakata-contextmenu-disabled>a>i{-webkit-filter:grayscale(100%);filter:grayscale(100%)}.vakata-context .vakata-contextmenu-shortcut{font-size:.8em;color:silver;opacity:.5;display:none}.vakata-context-rtl ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context-rtl li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAINjI+AC7rWHIsPtmoxLAA7);background-position:left center;background-repeat:no-repeat}.vakata-context-rtl li>a>i{margin:0 -2em 0 0}.vakata-context-rtl li>a .vakata-contextmenu-sep{margin:0 0 0 .5em;border-left-color:#fff;background:#e2e3e3}.vakata-context-rtl .vakata-context-separator>a{margin:0 2.4em 0 0;border-left:0;border-right:1px solid #e2e3e3}.vakata-context-rtl .vakata-context-left ul{right:auto;left:100%;margin-left:-4px;margin-right:auto}#jstree-marker{position:absolute;top:0;left:0;margin:-5px 0 0;padding:0;border-right:0;border-top:5px solid transparent;border-bottom:5px solid transparent;border-left:5px solid;width:0;height:0;font-size:0;line-height:0}#jstree-dnd{line-height:16px;margin:0;padding:4px}#jstree-dnd .jstree-icon{display:inline-block;text-decoration:none;margin:0 2px 0 0;padding:0;width:16px;height:16px}#jstree-dnd .jstree-copy{display:inline-block;text-decoration:none;margin:0 2px;padding:0;width:16px;height:16px}#jstree-dnd .jstree-ok{background:green}#jstree-dnd .jstree-er{background:red}.jstree-default .jstree-node{background-color:transparent;min-height:24px;line-height:24px;margin-left:24px;min-width:24px;background-image:url(32px.png);background-position:-292px -4px;background-repeat:repeat-y}.jstree-default .jstree-icon{background-repeat:no-repeat;background-color:transparent;width:24px;height:24px;line-height:24px;background-image:url(32px.png)}.jstree-default .jstree-icon:empty{width:24px;height:24px;line-height:24px}.jstree-default .jstree-anchor{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;line-height:24px;height:24px}.jstree-default .jstree-anchor>.jstree-undetermined{background-position:-196px -4px}.jstree-default .jstree-anchor>.jstree-undetermined:hover{background-position:-196px -36px}.jstree-default .jstree-animated{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s}.jstree-default .jstree-wholerow{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;box-sizing:border-box;height:24px}.jstree-default .jstree-context,.jstree-default .jstree-hovered{box-shadow:inset 0 0 1px #ccc}.jstree-default .jstree-clicked{background:#beebff;border-radius:2px;box-shadow:inset 0 0 1px #999}.jstree-default .jstree-no-icons .jstree-anchor>.jstree-themeicon{display:none}.jstree-default .jstree-disabled{background:0 0;color:#666}.jstree-default .jstree-disabled>.jstree-icon{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-disabled.jstree-hovered{background:0 0;box-shadow:none}.jstree-default .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default .jstree-search{font-style:italic;color:#8b0000;font-weight:700}.jstree-default .jstree-no-checkboxes .jstree-checkbox{display:none!important}.jstree-default>.jstree-striped{min-width:100%;display:inline-block;background:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAAkCAMAAAB/qqA+AAAABlBMVEUAAAAAAAClZ7nPAAAAAnRSTlMNAMM9s3UAAAAXSURBVHjajcEBAQAAAIKg/H/aCQZ70AUBjAATb6YPDgAAAABJRU5ErkJggg==) left top/auto 48px}.jstree-default>.jstree-wholerow-ul .jstree-clicked,.jstree-default>.jstree-wholerow-ul .jstree-hovered{background:0 0;box-shadow:none;border-radius:0}.jstree-default .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default .jstree-wholerow-clicked{background:#beebff;background:-webkit-gradient(linear,left top,left bottom,from(#beebff),to(#a8e4ff));background:linear-gradient(to bottom,#beebff 0,#a8e4ff 100%)}.jstree-default .jstree-last{background:0 0}.jstree-default .jstree-open>.jstree-ocl{background-position:-132px -4px}.jstree-default .jstree-closed>.jstree-ocl{background-position:-100px -4px}.jstree-default .jstree-leaf>.jstree-ocl{background-position:-68px -4px}.jstree-default .jstree-themeicon{background-position:-260px -4px}.jstree-default>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default>.jstree-no-dots .jstree-node{background:0 0}.jstree-default>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -4px}.jstree-default>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -4px}.jstree-default .jstree-checkbox{background-position:-164px -4px}.jstree-default .jstree-checkbox:hover{background-position:-164px -36px}.jstree-default .jstree-checked>.jstree-checkbox{background-position:-228px -4px}.jstree-default .jstree-checked>.jstree-checkbox:hover{background-position:-228px -36px}.jstree-default .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default .jstree-file{background:url(32px.png) -100px -68px no-repeat}.jstree-default .jstree-folder{background:url(32px.png) -260px -4px no-repeat}.jstree-default .jstree-ellipsis{overflow:hidden}.jstree-default .jstree-ellipsis .jstree-anchor{width:calc(100% - 29px);text-overflow:ellipsis;overflow:hidden}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked{background:0 0;box-shadow:none}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked.jstree-hovered{background:#e7f4f9}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked{background:0 0}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked.jstree-wholerow-hovered{background:#e7f4f9}.jstree-default.jstree-rtl .jstree-node{margin-right:24px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABgAAAACAQMAAAB49I5GAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMOBgAAGAAJMwQHdQAAAABJRU5ErkJggg==)}.jstree-default.jstree-rtl .jstree-last{background:0 0}.jstree-default.jstree-rtl .jstree-open>.jstree-ocl{background-position:-132px -36px}.jstree-default.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-100px -36px}.jstree-default.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-68px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -36px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-228px -4px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-228px -36px}#jstree-dnd.jstree-default{line-height:24px;padding:0 4px}#jstree-dnd.jstree-default .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-4px -68px}#jstree-dnd.jstree-default .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-36px -68px}#jstree-dnd.jstree-default i{background:0 0;width:24px;height:24px;line-height:24px}.jstree-default-small .jstree-node{min-height:18px;line-height:18px;margin-left:18px;min-width:18px;background-image:url(32px.png);background-position:-295px -7px;background-repeat:repeat-y}.jstree-default-small .jstree-anchor{line-height:18px;height:18px}.jstree-default-small .jstree-anchor>.jstree-undetermined{background-position:-199px -7px}.jstree-default-small .jstree-anchor>.jstree-undetermined:hover{background-position:-199px -39px}.jstree-default-small .jstree-icon{width:18px;height:18px;line-height:18px;background-image:url(32px.png)}.jstree-default-small .jstree-icon:empty{width:18px;height:18px;line-height:18px}.jstree-default-small .jstree-wholerow{height:18px}.jstree-default-small .jstree-last{background:0 0}.jstree-default-small .jstree-open>.jstree-ocl{background-position:-135px -7px}.jstree-default-small .jstree-closed>.jstree-ocl{background-position:-103px -7px}.jstree-default-small .jstree-leaf>.jstree-ocl{background-position:-71px -7px}.jstree-default-small .jstree-themeicon{background-position:-263px -7px}.jstree-default-small>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -7px}.jstree-default-small>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -7px}.jstree-default-small .jstree-disabled,.jstree-default-small .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-small .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-small .jstree-checkbox{background-position:-167px -7px}.jstree-default-small .jstree-checkbox:hover{background-position:-167px -39px}.jstree-default-small .jstree-checked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small .jstree-checked>.jstree-checkbox:hover{background-position:-231px -39px}.jstree-default-small .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-small>.jstree-striped{background-size:auto 36px}.jstree-default-small .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-small>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-small>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-small .jstree-file{background:url(32px.png) -103px -71px no-repeat}.jstree-default-small .jstree-folder{background:url(32px.png) -263px -7px no-repeat}.jstree-default-small .jstree-ellipsis{overflow:hidden}.jstree-default-small .jstree-ellipsis .jstree-anchor{width:calc(100% - 23px);text-overflow:ellipsis;overflow:hidden}.jstree-default-small.jstree-rtl .jstree-node{margin-right:18px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABIAAAACAQMAAABv1h6PAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMHBgAAiABBI4gz9AAAAABJRU5ErkJggg==)}.jstree-default-small.jstree-rtl .jstree-last{background:0 0}.jstree-default-small.jstree-rtl .jstree-open>.jstree-ocl{background-position:-135px -39px}.jstree-default-small.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-103px -39px}.jstree-default-small.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-71px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -39px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-231px -39px}#jstree-dnd.jstree-default-small{line-height:18px;padding:0 4px}#jstree-dnd.jstree-default-small .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-7px -71px}#jstree-dnd.jstree-default-small .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-39px -71px}#jstree-dnd.jstree-default-small i{background:0 0;width:18px;height:18px;line-height:18px}.jstree-default-large .jstree-node{min-height:32px;line-height:32px;margin-left:32px;min-width:32px;background-image:url(32px.png);background-position:-288px 0;background-repeat:repeat-y}.jstree-default-large .jstree-anchor{line-height:32px;height:32px}.jstree-default-large .jstree-anchor>.jstree-undetermined{background-position:-192px 0}.jstree-default-large .jstree-anchor>.jstree-undetermined:hover{background-position:-192px -32px}.jstree-default-large .jstree-icon{width:32px;height:32px;line-height:32px;background-image:url(32px.png)}.jstree-default-large .jstree-icon:empty{width:32px;height:32px;line-height:32px}.jstree-default-large .jstree-wholerow{height:32px}.jstree-default-large .jstree-last{background:0 0}.jstree-default-large .jstree-open>.jstree-ocl{background-position:-128px 0}.jstree-default-large .jstree-closed>.jstree-ocl{background-position:-96px 0}.jstree-default-large .jstree-leaf>.jstree-ocl{background-position:-64px 0}.jstree-default-large .jstree-themeicon{background-position:-256px 0}.jstree-default-large>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px 0}.jstree-default-large>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 0}.jstree-default-large .jstree-disabled,.jstree-default-large .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-large .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-large .jstree-checkbox{background-position:-160px 0}.jstree-default-large .jstree-checkbox:hover{background-position:-160px -32px}.jstree-default-large .jstree-checked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large .jstree-checked>.jstree-checkbox:hover{background-position:-224px -32px}.jstree-default-large .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-large>.jstree-striped{background-size:auto 64px}.jstree-default-large .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-large>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-large>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-large .jstree-file{background:url(32px.png) -96px -64px no-repeat}.jstree-default-large .jstree-folder{background:url(32px.png) -256px 0 no-repeat}.jstree-default-large .jstree-ellipsis{overflow:hidden}.jstree-default-large .jstree-ellipsis .jstree-anchor{width:calc(100% - 37px);text-overflow:ellipsis;overflow:hidden}.jstree-default-large.jstree-rtl .jstree-node{margin-right:32px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAACAQMAAAAD0EyKAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjgIIGBgABCgCBvVLXcAAAAABJRU5ErkJggg==)}.jstree-default-large.jstree-rtl .jstree-last{background:0 0}.jstree-default-large.jstree-rtl .jstree-open>.jstree-ocl{background-position:-128px -32px}.jstree-default-large.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-96px -32px}.jstree-default-large.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-64px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 -32px}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-224px -32px}#jstree-dnd.jstree-default-large{line-height:32px;padding:0 4px}#jstree-dnd.jstree-default-large .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:0 -64px}#jstree-dnd.jstree-default-large .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-32px -64px}#jstree-dnd.jstree-default-large i{background:0 0;width:32px;height:32px;line-height:32px}@media (max-width:768px){#jstree-dnd.jstree-dnd-responsive{line-height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}#jstree-dnd.jstree-dnd-responsive>i{background:0 0;width:40px;height:40px}#jstree-dnd.jstree-dnd-responsive>.jstree-ok{background-image:url(40px.png);background-position:0 -200px;background-size:120px 240px}#jstree-dnd.jstree-dnd-responsive>.jstree-er{background-image:url(40px.png);background-position:-40px -200px;background-size:120px 240px}#jstree-marker.jstree-dnd-responsive{border-left-width:10px;border-top-width:10px;border-bottom-width:10px;margin-top:-10px}.jstree-default-responsive .jstree-icon{width:40px;height:40px;line-height:40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-icon:empty{width:40px;height:40px;line-height:40px}.jstree-default-responsive .jstree-node{background:url(40px.png) -80px 0/120px 240px repeat-y;min-height:40px;line-height:40px;margin-left:40px;min-width:40px;white-space:nowrap}.jstree-default-responsive .jstree-node>.jstree-ocl{background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-leaf>.jstree-ocl{background:-40px -120px}.jstree-default-responsive .jstree-anchor{line-height:40px;height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}.jstree-default-responsive .jstree-anchor>.jstree-undetermined,.jstree-default-responsive .jstree-anchor>.jstree-undetermined:hover{background-position:0 -120px}.jstree-default-responsive>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-responsive .jstree-ocl{background-size:120px 240px}.jstree-default-responsive .jstree-themeicon{background-position:-40px -40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox{background-position:-40px -80px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox:hover{background-position:-40px -80px}.jstree-default-responsive .jstree-open>.jstree-ocl{background-position:0 0!important}.jstree-default-responsive .jstree-closed>.jstree-ocl{background-position:0 -40px!important}.jstree-default-responsive .jstree-checked>.jstree-checkbox,.jstree-default-responsive .jstree-checked>.jstree-checkbox:hover{background-position:0 -80px}.jstree-default-responsive>.jstree-striped{background:0 0}.jstree-default-responsive .jstree-wholerow{border-top:1px solid rgba(255,255,255,.7);border-bottom:1px solid rgba(64,64,64,.2);background:#ebebeb;height:40px}.jstree-default-responsive .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default-responsive .jstree-wholerow-clicked{background:#beebff}.jstree-default-responsive .jstree-children .jstree-last>.jstree-wholerow{box-shadow:inset 0 -6px 3px -5px #666}.jstree-default-responsive .jstree-children .jstree-open>.jstree-wholerow{box-shadow:inset 0 6px 3px -5px #666;border-top:0}.jstree-default-responsive .jstree-children .jstree-open+.jstree-open{box-shadow:none}.jstree-default-responsive .jstree-last{background:0 0}.jstree-default-responsive .jstree-last>.jstree-ocl{background-position:-40px -160px}.jstree-default-responsive .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-responsive .jstree-file{background:url(40px.png) 0 -160px/120px 240px no-repeat}.jstree-default-responsive .jstree-folder{background:url(40px.png) -40px -40px/120px 240px no-repeat}.jstree-default-responsive.jstree-rtl .jstree-node{margin-left:0;margin-right:40px;background:0 0}.jstree-default-responsive.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-default-responsive.jstree-rtl .jstree-leaf>.jstree-ocl{background:0 0}.jstree-default-responsive.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-40px 0!important}.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox,.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:0 -80px}}.jstree-default .jstree-context,.jstree-default .jstree-hovered{background:#e7f4f9;border-radius:2px;box-shadow:inset 0 0 1px #ccc}"]
            }] }
];
/** @nocollapse */
TreeComponent.ctorParameters = () => [
    { type: OrgTreeService }
];
TreeComponent.propDecorators = {
    treeRequest: [{ type: Input, args: ['treerequest',] }],
    topNode: [{ type: Input, args: ['topnode',] }],
    allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
    reload: [{ type: Input }],
    allowCheckbox: [{ type: Input }],
    checkboxProperty: [{ type: Input }],
    treeData: [{ type: Input }],
    treeDataChange: [{ type: Output }],
    resource: [{ type: Input }],
    action: [{ type: Output }],
    resultChange: [{ type: Output }],
    result: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    TreeComponent.prototype.resultValue;
    /** @type {?} */
    TreeComponent.prototype.errorText;
    /** @type {?} */
    TreeComponent.prototype.treeRequest;
    /** @type {?} */
    TreeComponent.prototype.topNode;
    /** @type {?} */
    TreeComponent.prototype.allowMultipleSelection;
    /** @type {?} */
    TreeComponent.prototype.reload;
    /** @type {?} */
    TreeComponent.prototype.allowCheckbox;
    /** @type {?} */
    TreeComponent.prototype.checkboxProperty;
    /** @type {?} */
    TreeComponent.prototype.treeData;
    /** @type {?} */
    TreeComponent.prototype.treeDataChange;
    /** @type {?} */
    TreeComponent.prototype.resource;
    /** @type {?} */
    TreeComponent.prototype.action;
    /** @type {?} */
    TreeComponent.prototype.resultChange;
    /** @type {?} */
    TreeComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    TreeComponent.prototype.registerOnTouchFn;
    /**
     * @type {?}
     * @private
     */
    TreeComponent.prototype.helper;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidHJlZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RyZWUvdHJlZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFZLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUN4RixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDakUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBY3JILE1BQU0sT0FBTyxhQUFhOzs7O0lBd0N4QixZQUFvQixNQUFzQjtRQUF0QixXQUFNLEdBQU4sTUFBTSxDQUFnQjtRQXJDMUMsY0FBUyxHQUFHLEVBQUUsQ0FBQztRQUdHLFlBQU8sR0FBRyxJQUFJLEtBQUssRUFBWSxDQUFDO1FBQ2pCLDJCQUFzQixHQUFHLEtBQUssQ0FBQztRQUN2RCxXQUFNLEdBQUcsS0FBSyxDQUFDO1FBQ2Ysa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIscUJBQWdCLEdBQWlCO1lBQ3hDLFdBQVcsRUFBRSxLQUFLO1lBQ2xCLFVBQVUsRUFBRSxLQUFLO1lBQ2pCLGFBQWEsRUFBRSxLQUFLO1NBQ3JCLENBQUM7UUFFUSxtQkFBYyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVELFdBQU0sR0FBRyxJQUFJLFlBQVksRUFBVyxDQUFDO1FBRy9DLGlCQUFZLEdBQ1YsSUFBSSxZQUFZLEVBQThCLENBQUM7UUFlakQsdUJBQWtCOzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRSxHQUFHLENBQUMsRUFBQztRQUNsQyxzQkFBaUI7OztRQUFHLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztJQUc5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QixXQUFXLEVBQUUsVUFBVTs7O3dCQUFDLEdBQUcsRUFBRSxDQUFDLGFBQWEsRUFBQzt3QkFDNUMsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQzs7YUFDSDs7OztZQWRRLGNBQWM7OzswQkFvQnBCLEtBQUssU0FBQyxhQUFhO3NCQUNuQixLQUFLLFNBQUMsU0FBUztxQ0FDZixLQUFLLFNBQUMsd0JBQXdCO3FCQUM5QixLQUFLOzRCQUNMLEtBQUs7K0JBQ0wsS0FBSzt1QkFLTCxLQUFLOzZCQUNMLE1BQU07dUJBQ04sS0FBSztxQkFDTCxNQUFNOzJCQUVOLE1BQU07cUJBS04sS0FBSzs7OztJQXhCTixvQ0FBd0M7O0lBRXhDLGtDQUFlOztJQUVmLG9DQUE0Qzs7SUFDNUMsZ0NBQWtEOztJQUNsRCwrQ0FBZ0U7O0lBQ2hFLCtCQUF3Qjs7SUFDeEIsc0NBQStCOztJQUMvQix5Q0FJRTs7SUFDRixpQ0FBdUI7O0lBQ3ZCLHVDQUFzRTs7SUFDdEUsaUNBQTZDOztJQUM3QywrQkFBK0M7O0lBRS9DLHFDQUVpRDs7SUFlakQsMkNBQWtDOztJQUNsQywwQ0FBOEI7Ozs7O0lBRWxCLCtCQUE4QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEFjdGlvbiB9IGZyb20gJy4vLi4vZ3JpZC9ncmlkYWN0aW9uJztcclxuaW1wb3J0IHsgTkdfVkFMVUVfQUNDRVNTT1IsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgRUFjdGlvbiB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9yZ1RyZWVTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvb3JnLXRyZWUuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSwgQ2hlY2tib3hQcm9wIH0gZnJvbSAnLi90cmVlLmludGVyZmFjZSc7XHJcbmRlY2xhcmUgdmFyICQ6IGFueTtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1vcmctdHJlZScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RyZWUuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3RyZWUuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRyZWVDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVHJlZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgcmVzdWx0VmFsdWU6IFRyZWVOb2RlIHwgQXJyYXk8VHJlZU5vZGU+O1xyXG5cclxuICBlcnJvclRleHQgPSAnJztcclxuXHJcbiAgQElucHV0KCd0cmVlcmVxdWVzdCcpIHRyZWVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3RvcG5vZGUnKSB0b3BOb2RlID0gbmV3IEFycmF5PFRyZWVOb2RlPigpO1xyXG4gIEBJbnB1dCgnYWxsb3dtdWx0aXBsZXNlbGVjdGlvbicpIGFsbG93TXVsdGlwbGVTZWxlY3Rpb24gPSBmYWxzZTtcclxuICBASW5wdXQoKSByZWxvYWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBhbGxvd0NoZWNrYm94ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgY2hlY2tib3hQcm9wZXJ0eTogQ2hlY2tib3hQcm9wID0ge1xyXG4gICAgdGhyZWVfc3RhdGU6IGZhbHNlLFxyXG4gICAgd2hvbGVfbm9kZTogZmFsc2UsXHJcbiAgICB0aWVfc2VsZWN0aW9uOiBmYWxzZVxyXG4gIH07XHJcbiAgQElucHV0KCkgdHJlZURhdGE6IGFueTtcclxuICBAT3V0cHV0KCkgdHJlZURhdGFDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+ID1cclxuICAgIG5ldyBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWwpID0+IHsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBoZWxwZXI6IE9yZ1RyZWVTZXJ2aWNlKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpOiB2b2lkIHtcclxuICAgIHRoaXMucG9wdWxhdGVUcmVlKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAoY2hhbmdlcy5yZWxvYWQgIT09IHVuZGVmaW5lZCAmJiAoY2hhbmdlcy5yZWxvYWQuZmlyc3RDaGFuZ2UgfHxcclxuICAgICAgKGNoYW5nZXMucmVsb2FkLmN1cnJlbnRWYWx1ZSAhPT0gY2hhbmdlcy5yZWxvYWQucHJldmlvdXNWYWx1ZSkpKSB7XHJcbiAgICAgIGlmICh0aGlzLnJlbG9hZCkge1xyXG4gICAgICAgIGlmKHRoaXMuYWxsb3dDaGVja2JveCA9PSB0cnVlKVxyXG4gICAgICAgICAgJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUoJ2Rlc3Ryb3knKTtcclxuICAgICAgICB0aGlzLnBvcHVsYXRlVHJlZShudWxsLCBudWxsLCB7IHJlbG9hZDogdHJ1ZSB9KTtcclxuICAgICAgICB0aGlzLnJlbG9hZCA9IGZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBwb3B1bGF0ZVRyZWUobGV2ZWw/LCB0eXBlPywgY29uZmlnPykge1xyXG4gICAgdGhpcy5oZWxwZXIuZ2V0VHJlZUxpc3QodGhpcy50cmVlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICBsZXQgdG9wTm9kZSA9IHRoaXMudG9wTm9kZTtcclxuICAgICAgdG9wTm9kZVswXS5jaGlsZHJlbiA9IHJlc3BvbnNlLmNsaWVudDtcclxuICAgICAgdGhpcy5lcnJvclRleHQgPSByZXNwb25zZS5lcnJvclRleHQ7XHJcbiAgICAgIHRoaXMudHJlZURhdGEgPSByZXNwb25zZTtcclxuICAgICAgdGhpcy50cmVlRGF0YUNoYW5nZS5lbWl0KHJlc3BvbnNlKTtcclxuICAgICAgdGhpcy50cmVlRE9NKHRvcE5vZGUsIGNvbmZpZyk7XHJcbiAgICAgIHRoaXMuYWN0aW9uLmVtaXQoRUFjdGlvbi5PTlJFQURZKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICB0cmVlRE9NKGRhdGEsIGNvbmZpZykge1xyXG4gICAgaWYgKGNvbmZpZyAmJiBjb25maWcucmVsb2FkKSB7XHJcbiAgICAgIGlmICghJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkpIHtcclxuICAgICAgICB0aGlzLkNyZWF0ZVRyZWVET00oZGF0YSk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgbGV0IHNlbGYgPSB0aGlzO1xyXG4gICAgICAgICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKHRydWUpLnNldHRpbmdzLmNvcmUuZGF0YSA9IGZ1bmN0aW9uIChvYmosIGNiKSB7XHJcbiAgICAgICAgICBpZiAob2JqLmlkID09PSAnIycpIHtcclxuICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBkYXRhKTtcclxuICAgICAgICAgICAgJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuX2RhdGEuY29yZS5zdGF0ZS5jb3JlLm9wZW4gPSBbXTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIC8vIHRoaXMucmdoQ2hpbGROb2RlLnBhcmVudEZ1bmNJZCA9IG9iai5vcmlnaW5hbC5pZDtcclxuICAgICAgICAgICAgbGV0IHJlcXVlc3RJOiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICB1cmw6IG9iai5vcmlnaW5hbC5fbGlua3MuY2hpbGRyZW4uaHJlZixcclxuICAgICAgICAgICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBzZWxmLmhlbHBlci5jaGlsZE5vZGVMaXN0KHJlcXVlc3RJKS5zdWJzY3JpYmUoKGNoaWxkTm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIGNiLmNhbGwodGhpcywgY2hpbGROb2RlKTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfTtcclxuICAgICAgICAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSgpLnJlZnJlc2goKTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5DcmVhdGVUcmVlRE9NKGRhdGEpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgQ3JlYXRlVHJlZURPTShkYXRhKSB7XHJcbiAgICB2YXIgc2VsZiA9IHRoaXM7XHJcbiAgICAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh7XHJcbiAgICAgIGNvcmU6IHtcclxuICAgICAgICBtdWx0aXBsZTogdGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uLFxyXG4gICAgICAgIGRhdGE6IGZ1bmN0aW9uIChvYmosIGNiKSB7XHJcbiAgICAgICAgICBpZiAob2JqLmlkID09PSAnIycpIHtcclxuICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBkYXRhKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGxldCByZXF1ZXN0STogSVJlcXVlc3QgPSB7XHJcbiAgICAgICAgICAgICAgdXJsOiBvYmoub3JpZ2luYWwuX2xpbmtzLmNoaWxkcmVuLmhyZWYsXHJcbiAgICAgICAgICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBzZWxmLmhlbHBlci5jaGlsZE5vZGVMaXN0KHJlcXVlc3RJKS5zdWJzY3JpYmUoKGNoaWxkTm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIGNiLmNhbGwodGhpcywgY2hpbGROb2RlKTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9LFxyXG4gICAgICB0aGVtZXM6IHtcclxuICAgICAgICB0aGVtZTogJ2NsYXNzaWMnLFxyXG4gICAgICAgIGRvdHM6IHRydWUsXHJcbiAgICAgICAgaWNvbnM6IHRydWVcclxuICAgICAgfSxcclxuICAgICAgY2hlY2tib3g6IHRoaXMuZ2V0Q2hlY2tib3hQcm9wZXJ0aWVzKCksXHJcbiAgICAgIHBsdWdpbnM6IHRoaXMuZ2V0UGx1Z2lucygpLFxyXG4gICAgICBjb250ZXh0bWVudToge1xyXG4gICAgICAgIHNlbGVjdF9ub2RlOiBmYWxzZSxcclxuICAgICAgICBpdGVtczogdGhpcy5yZXBvcnRNZW51XHJcbiAgICAgIH1cclxuXHJcbiAgICB9KTtcclxuXHJcbiAgICAkKCcjdHJlZWNvbnRhaW5lcicpLm9uKCdjaGFuZ2VkLmpzdHJlZScsIChlLCBub2RlKSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93Q2hlY2tib3ggIT0gdHJ1ZSkge1xyXG4gICAgICAgIGlmIChub2RlLmFjdGlvbiA9PT0gJ3NlbGVjdF9ub2RlJykge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSBub2RlLm5vZGUub3JpZ2luYWwgYXMgVHJlZU5vZGU7XHJcbiAgICAgICAgICB0aGlzLmFjdGlvbi5lbWl0KEVBY3Rpb24uU0VMRUNUKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgICQoJyN0cmVlY29udGFpbmVyJykub24oJ2NsaWNrJywgJy5qc3RyZWUtZGlzYWJsZWQnLCAoZSwgZGF0YSkgPT4ge1xyXG4gICAgICBpZiAodGhpcy5hbGxvd0NoZWNrYm94ICE9IHRydWUpIHtcclxuICAgICAgICBsZXQgbm9kZU1vZGVsID0gbmV3IE9iamVjdCgpO1xyXG4gICAgICAgIGNvbnN0IG5vZGVJZCA9IGUuY3VycmVudFRhcmdldC5pZC5zcGxpdCgnXycpWzBdO1xyXG4gICAgICAgIGlmIChub2RlSWQpIHtcclxuICAgICAgICAgIGNvbnN0IGpzdHJlZURvbU1vZGVsID0gJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuX21vZGVsLmRhdGE7XHJcbiAgICAgICAgICBpZiAoanN0cmVlRG9tTW9kZWwpIHtcclxuICAgICAgICAgICAgbm9kZU1vZGVsID0ganN0cmVlRG9tTW9kZWxbbm9kZUlkXS5vcmlnaW5hbDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChub2RlTW9kZWxbJ2lkJ10pIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0gbm9kZU1vZGVsIGFzIFRyZWVOb2RlO1xyXG4gICAgICAgICAgdGhpcy5hY3Rpb24uZW1pdChFQWN0aW9uLlNFTEVDVCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICAkKCcjdHJlZWNvbnRhaW5lcicpLm9uKCdvcGVuX25vZGUuanN0cmVlJywgZnVuY3Rpb24gKGUsIGRhdGEpIHtcclxuICAgICAgY29uc29sZS5sb2coJ2V2ZW50JywgZSk7XHJcbiAgICAgIGNvbnNvbGUubG9nKCdldmVudCBkYXRhJywgZGF0YSk7XHJcbiAgICAgIC8vIG9yZ2hpZXJhcmNoeVNlcnZpY2UuZ2V0VHJlZURldGFpbHMoKS50aGVuKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAvLyAgICAgICAgZGF0YS5pbnN0YW5jZS5jcmVhdGVfbm9kZShkYXRhLm5vZGUsIFt7IFwiaWRcIjogMiwgXCJ0ZXh0XCI6IFwiQ2hpbGQgbm9kZSAxXCIsIFwiY2hpbGRyZW5cIjogdHJ1ZSB9LHsgXCJpZFwiOiAzLCBcInRleHRcIjogXCJDaGlsZCBub2RlIDJcIiB9XSlcclxuICAgICAgLy8gICAgIC8vIGNiLmNhbGwodGhpcyxcclxuICAgICAgLy8gICAgIC8vICAgICBbJ1Jvb3QgMjInLCAnUm9vdCAyJ10pO1xyXG4gICAgICAvLyB9KVxyXG4gICAgfSk7XHJcblxyXG4gICAgJCgnI3RyZWVjb250YWluZXInKS5vbihcImNoZWNrX25vZGUuanN0cmVlIHVuY2hlY2tfbm9kZS5qc3RyZWVcIiwgKGUsIGRhdGEpID0+IHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9PSB0cnVlKSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSBbXTtcclxuICAgICAgICBsZXQgc2VsZWN0ZWROb2RlcyA9ICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKHRydWUpLmdldF9jaGVja2VkKCk7XHJcbiAgICAgICAgc2VsZWN0ZWROb2Rlcy5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgKHRoaXMucmVzdWx0IGFzIFRyZWVOb2RlW10pLnB1c2goJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuX21vZGVsLmRhdGFbZWxlbWVudF0ub3JpZ2luYWwgYXMgVHJlZU5vZGUpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIGlmIChkYXRhLm5vZGUuc3RhdGUuY2hlY2tlZClcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0gZGF0YS5ub2RlLm9yaWdpbmFsIGFzIFRyZWVOb2RlO1xyXG4gICAgICAgIGVsc2VcclxuICAgICAgICAgIHRoaXMucmVzdWx0ID0ge30gYXMgVHJlZU5vZGU7XHJcbiAgICAgICAgdGhpcy5hY3Rpb24uZW1pdChFQWN0aW9uLkNIRUNLRUQpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIGdldFBsdWdpbnMoKSB7XHJcbiAgICBsZXQgcGx1Z2lucyA9IFsnY29udGV4dG1lbnUnLCAndGhlbWVzJywgJ2pzb25fZGF0YSddO1xyXG4gICAgaWYgKHRoaXMuYWxsb3dDaGVja2JveCA9PSB0cnVlKSB7XHJcbiAgICAgIHBsdWdpbnMucHVzaChcImNoZWNrYm94XCIpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHBsdWdpbnM7XHJcbiAgfVxyXG5cclxuICBnZXRDaGVja2JveFByb3BlcnRpZXMoKSB7XHJcbiAgICBsZXQgcHJvcGVydGllcyA9IHt9O1xyXG4gICAgaWYgKHRoaXMuYWxsb3dDaGVja2JveCA9PSB0cnVlICYmIHRoaXMuY2hlY2tib3hQcm9wZXJ0eSAhPSBudWxsICYmIE9iamVjdC5rZXlzKHRoaXMuY2hlY2tib3hQcm9wZXJ0eSkubGVuZ3RoID4gMCkge1xyXG4gICAgICBPYmplY3QuYXNzaWduKHByb3BlcnRpZXMsIHRoaXMuY2hlY2tib3hQcm9wZXJ0eSk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcHJvcGVydGllcztcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25Ub3VjaEZuID0gZm47XHJcbiAgfVxyXG5cclxuICByZXBvcnRNZW51KG5vZGUpIHtcclxuICAgIC8vIGJ1aWxkIHlvdXIgbWVudSBkZXBlbmRpbmcgb24gbm9kZSBpZFxyXG4gICAgcmV0dXJuIHtcclxuICAgICAgY3JlYXRlSXRlbToge1xyXG4gICAgICAgIGxhYmVsOiAnRXhwYW5kJyxcclxuICAgICAgICAvLyBcImFjdGlvblwiOiBmdW5jdGlvbiAob2JqKSB7IGFsZXJ0KG9iai50ZXh0KCkpIH0sXHJcbiAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgIHN1Ym1lbnU6IHtcclxuICAgICAgICAgIGNvbXBhbnk6IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdDb21hcG55JyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpOyB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnQ08nLCB0ZXh0OiAnQ29tcGFueScsIGlkOiAxMDA2LCBsZXZlbDogMiB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIG9wZXJhdGlvbjoge1xyXG4gICAgICAgICAgICBsYWJlbDogJ09wZXJhdGlvbicsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKSB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnTycsIHRleHQ6ICdPcGVyYXRpb24nLCBpZDogMTAwNywgbGV2ZWw6IDMgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICByZWdpb246IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdSZWdpb24nLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSkgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ1InLCB0ZXh0OiAnUmVnaW9uJywgaWQ6IDEwMDgsIGxldmVsOiA0IH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgZGl2aXNpb246IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdEaXZpc2lvbicsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKSB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnRCcsIHRleHQ6ICdEaXZpc2lvbicsIGlkOiAxMDA5LCBsZXZlbDogNSB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIGxvY2F0aW9uOiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnTG9jYXRpb24nLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSkgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ0wnLCB0ZXh0OiAnTG9jYXRpb24nLCBpZDogMTAxMCwgbGV2ZWw6IDYgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICBmYWNpbGl0eToge1xyXG4gICAgICAgICAgICBsYWJlbDogJ0ZhY2lsaXR5JyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpOyB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnRicsIHRleHQ6ICdGYWNpbGl0eScsIGlkOiAxMDExLCBsZXZlbDogNyB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIGRlcGFydG1lbnQ6IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdEZXBhcnRtZW50JyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpIH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdEVCcsIHRleHQ6ICdEZXBhcnRtZW50JywgaWQ6IDEwMTIsIGxldmVsOiA4IH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgZXhwYW5kVHJlZU5vZGUobm9kZSkge1xyXG4gICAgbGV0IGluc3QgPSAkLmpzdHJlZS5yZWZlcmVuY2Uobm9kZS5yZWZlcmVuY2UpXHJcbiAgICAgICwgaXRlbSA9IGluc3QuZ2V0X25vZGUobm9kZS5yZWZlcmVuY2UpXHJcbiAgICAgICwgbGV2ZWwgPSBub2RlLml0ZW0ubGV2ZWxcclxuICB9XHJcblxyXG4gIGRpc2FibGVOb2RlTGV2ZWwobm9kZSkge1xyXG4gICAgdmFyIGluc3QgPSAkLmpzdHJlZS5yZWZlcmVuY2Uobm9kZS5yZWZlcmVuY2UpXHJcbiAgICAgICwgaXRlbSA9IGluc3QuZ2V0X25vZGUobm9kZS5yZWZlcmVuY2UpXHJcbiAgICAgICwgbGV2ZWwgPSBub2RlLml0ZW0ubGV2ZWxcclxuXHJcblxyXG4gIH1cclxuXHJcblxyXG59XHJcbiJdfQ==