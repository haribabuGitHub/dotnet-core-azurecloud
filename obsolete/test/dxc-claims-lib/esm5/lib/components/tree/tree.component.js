/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { EMethod, EAction } from './../../models/startup/configuration.model';
import { OrgTreeService } from '../../services/org-tree.service';
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
var TreeComponent = /** @class */ (function () {
    function TreeComponent(helper) {
        this.helper = helper;
        this.errorText = '';
        this.topNode = new Array();
        this.allowMultipleSelection = false;
        this.reload = false;
        this.treeDataChange = new EventEmitter();
        this.action = new EventEmitter();
        this.resultChange = new EventEmitter();
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        function () { });
    }
    Object.defineProperty(TreeComponent.prototype, "result", {
        get: /**
         * @return {?}
         */
        function () {
            return this.resultValue;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.resultValue = val;
            this.resultChange.emit(this.resultValue);
            this.registerOnChangeFn(this.resultValue);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    TreeComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.populateTree();
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    TreeComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (changes.reload !== undefined && (changes.reload.firstChange ||
            (changes.reload.currentValue !== changes.reload.previousValue))) {
            if (this.reload) {
                this.populateTree(null, null, { reload: true });
                this.reload = false;
            }
        }
    };
    /**
     * @private
     * @param {?=} level
     * @param {?=} type
     * @param {?=} config
     * @return {?}
     */
    TreeComponent.prototype.populateTree = /**
     * @private
     * @param {?=} level
     * @param {?=} type
     * @param {?=} config
     * @return {?}
     */
    function (level, type, config) {
        var _this = this;
        this.helper.getTreeList(this.treeRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        function (response) {
            /** @type {?} */
            var topNode = _this.topNode;
            topNode[0].children = response.client;
            _this.errorText = response.errorText;
            _this.treeData = response;
            _this.treeDataChange.emit(response);
            _this.treeDOM(topNode, config);
            _this.action.emit(EAction.ONREADY);
        }));
    };
    /**
     * @param {?} data
     * @param {?} config
     * @return {?}
     */
    TreeComponent.prototype.treeDOM = /**
     * @param {?} data
     * @param {?} config
     * @return {?}
     */
    function (data, config) {
        if (config && config.reload) {
            if (!$('#treecontainer').jstree(true)) {
                this.CreateTreeDOM(data);
            }
            else {
                /** @type {?} */
                var self_1 = this;
                $('#treecontainer').jstree(true).settings.core.data = (/**
                 * @param {?} obj
                 * @param {?} cb
                 * @return {?}
                 */
                function (obj, cb) {
                    var _this = this;
                    if (obj.id === '#') {
                        cb.call(this, data);
                        $('#treecontainer').jstree(true)._data.core.state.core.open = [];
                    }
                    else {
                        // this.rghChildNode.parentFuncId = obj.original.id;
                        /** @type {?} */
                        var requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self_1.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        function (childNode) {
                            cb.call(_this, childNode);
                        }));
                    }
                });
                $('#treecontainer').jstree().refresh();
            }
        }
        else {
            this.CreateTreeDOM(data);
        }
    };
    /**
     * @param {?} data
     * @return {?}
     */
    TreeComponent.prototype.CreateTreeDOM = /**
     * @param {?} data
     * @return {?}
     */
    function (data) {
        var _this = this;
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
                    var _this = this;
                    if (obj.id === '#') {
                        cb.call(this, data);
                    }
                    else {
                        /** @type {?} */
                        var requestI = {
                            url: obj.original._links.children.href,
                            methodtype: EMethod.GET
                        };
                        self.helper.childNodeList(requestI).subscribe((/**
                         * @param {?} childNode
                         * @return {?}
                         */
                        function (childNode) {
                            cb.call(_this, childNode);
                        }));
                    }
                })
            },
            themes: {
                theme: 'classic',
                dots: true,
                icons: true
            },
            plugins: ['contextmenu', 'themes', 'json_data'],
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
        function (e, node) {
            if (node.action === 'select_node') {
                _this.result = (/** @type {?} */ (node.node.original));
                _this.action.emit(EAction.SELECT);
            }
        }));
        $('#treecontainer').on('click', '.jstree-disabled', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        function (e, data) {
            /** @type {?} */
            var nodeModel = new Object();
            /** @type {?} */
            var nodeId = e.currentTarget.id.split('_')[0];
            if (nodeId) {
                /** @type {?} */
                var jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
                if (jstreeDomModel) {
                    nodeModel = jstreeDomModel[nodeId].original;
                }
            }
            if (nodeModel['id']) {
                _this.result = (/** @type {?} */ (nodeModel));
                _this.action.emit(EAction.SELECT);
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
    };
    /**
     * @param {?} val
     * @return {?}
     */
    TreeComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.resultValue = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    TreeComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnChangeFn = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    TreeComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnTouchFn = fn;
    };
    /**
     * @param {?} node
     * @return {?}
     */
    TreeComponent.prototype.reportMenu = /**
     * @param {?} node
     * @return {?}
     */
    function (node) {
        var _this = this;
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
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'CO', text: 'Company', id: 1006, level: 2 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    operation: {
                        label: 'Operation',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'O', text: 'Operation', id: 1007, level: 3 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    region: {
                        label: 'Region',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'R', text: 'Region', id: 1008, level: 4 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    division: {
                        label: 'Division',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'D', text: 'Division', id: 1009, level: 5 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    location: {
                        label: 'Location',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'L', text: 'Location', id: 1010, level: 6 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    facility: {
                        label: 'Facility',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'F', text: 'Facility', id: 1011, level: 7 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    },
                    department: {
                        label: 'Department',
                        action: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) { _this.expandTreeNode(node); }),
                        _class: 'class',
                        level: { value: 'DT', text: 'Department', id: 1012, level: 8 },
                        _disabled: (/**
                         * @param {?} node
                         * @return {?}
                         */
                        function (node) {
                            return _this.disableNodeLevel(node);
                        })
                    }
                }
            }
        };
    };
    /**
     * @param {?} node
     * @return {?}
     */
    TreeComponent.prototype.expandTreeNode = /**
     * @param {?} node
     * @return {?}
     */
    function (node) {
        /** @type {?} */
        var inst = $.jstree.reference(node.reference);
        /** @type {?} */
        var item = inst.get_node(node.reference);
        /** @type {?} */
        var level = node.item.level;
    };
    /**
     * @param {?} node
     * @return {?}
     */
    TreeComponent.prototype.disableNodeLevel = /**
     * @param {?} node
     * @return {?}
     */
    function (node) {
        /** @type {?} */
        var inst = $.jstree.reference(node.reference);
        /** @type {?} */
        var item = inst.get_node(node.reference);
        /** @type {?} */
        var level = node.item.level;
    };
    TreeComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-org-tree',
                    template: "<div id=\"treecontainer\" style=\"max-height: calc(100vh - 320px); min-height: 315px; overflow-y: auto;\"></div>",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TreeComponent; })),
                            multi: true
                        }],
                    styles: [".jstree-node{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none;white-space:nowrap}.jstree-children,.jstree-container-ul{display:block;margin:0;padding:0;list-style-type:none;list-style-image:none}.jstree-anchor{display:inline-block;color:#000;white-space:nowrap;padding:0 4px 0 1px;margin:0;vertical-align:top;text-decoration:none;color:inherit}.jstree-anchor:focus{outline:0}.jstree-anchor:active,.jstree-anchor:hover,.jstree-anchor:link,.jstree-anchor:visited{text-decoration:none;color:inherit}.jstree-anchor>.jstree-themeicon{margin-right:2px}.jstree-anchor>.jstree-themeicon-hidden{display:none}.jstree-icon,.jstree-icon:empty{display:inline-block;text-decoration:none;margin:0;padding:0;vertical-align:top;text-align:center}.jstree-ocl{cursor:pointer}.jstree-leaf>.jstree-ocl{cursor:default}.jstree .jstree-open>.jstree-children{display:block}.jstree .jstree-closed>.jstree-children,.jstree .jstree-leaf>.jstree-children,.jstree-hidden,.jstree-no-icons .jstree-themeicon,.jstree-node.jstree-hidden{display:none}.jstree-rtl .jstree-anchor{padding:0 1px 0 4px}.jstree-rtl .jstree-anchor>.jstree-themeicon{margin-left:2px;margin-right:0}.jstree-rtl .jstree-node{margin-left:0}.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-wholerow-ul{position:relative;display:inline-block;min-width:100%}.jstree-wholerow-ul .jstree-leaf>.jstree-ocl{cursor:pointer}.jstree-wholerow-ul .jstree-anchor,.jstree-wholerow-ul .jstree-icon{position:relative}.jstree-wholerow-ul .jstree-wholerow{width:100%;cursor:pointer;position:absolute;left:0;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none}.jstree-contextmenu .jstree-anchor{-webkit-user-select:none;-webkit-touch-callout:none}.vakata-context{display:none;margin:0;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999}.vakata-context ul{margin:-2.7em 0 0 -4px;padding:2px;position:absolute;background:#f5f5f5;border:1px solid #979797;box-shadow:2px 2px 2px #999;list-style:none;left:100%}.vakata-context .vakata-context-right ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context li{list-style:none}.vakata-context li>a{display:block;padding:0 2em;text-decoration:none;width:auto;color:#000;white-space:nowrap;line-height:2.4em;text-shadow:1px 1px 0 #fff;border-radius:1px}.vakata-context li>a:hover{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context li>a:focus{outline:0}.vakata-context li>a>i{text-decoration:none;display:inline-block;width:2.4em;height:2.4em;background:0 0;margin:0 0 0 -2em;vertical-align:top;text-align:center;line-height:2.4em}.vakata-context li>a>i:empty{width:2.4em;line-height:2.4em}.vakata-context li>a .vakata-contextmenu-sep{display:inline-block;width:1px;height:2.4em;background:#fff;margin:0 .5em 0 0;border-left:1px solid #e2e3e3}.vakata-context li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAIORI4JlrqN1oMSnmmZDQUAOw==);background-position:right center;background-repeat:no-repeat}.vakata-context .vakata-context-hover>a{position:relative;background-color:#e8eff7;box-shadow:0 0 2px #0a6aa1}.vakata-context .vakata-context-separator>a,.vakata-context .vakata-context-separator>a:hover{background:#fff;border:0;border-top:1px solid #e2e3e3;height:1px;min-height:1px;max-height:1px;padding:0;margin:0 0 0 2.4em;border-left:1px solid #e0e0e0;text-shadow:0 0 0 transparent;box-shadow:0 0 0 transparent;border-radius:0}.vakata-context .vakata-contextmenu-disabled a,.vakata-context .vakata-contextmenu-disabled a:hover{color:silver;background-color:transparent;border:0;box-shadow:0 0 0}.vakata-context .vakata-contextmenu-disabled>a>i{-webkit-filter:grayscale(100%);filter:grayscale(100%)}.vakata-context .vakata-contextmenu-shortcut{font-size:.8em;color:silver;opacity:.5;display:none}.vakata-context-rtl ul{left:auto;right:100%;margin-left:auto;margin-right:-4px}.vakata-context-rtl li>a.vakata-context-parent{background-image:url(data:image/gif;base64,R0lGODlhCwAHAIAAACgoKP///yH5BAEAAAEALAAAAAALAAcAAAINjI+AC7rWHIsPtmoxLAA7);background-position:left center;background-repeat:no-repeat}.vakata-context-rtl li>a>i{margin:0 -2em 0 0}.vakata-context-rtl li>a .vakata-contextmenu-sep{margin:0 0 0 .5em;border-left-color:#fff;background:#e2e3e3}.vakata-context-rtl .vakata-context-separator>a{margin:0 2.4em 0 0;border-left:0;border-right:1px solid #e2e3e3}.vakata-context-rtl .vakata-context-left ul{right:auto;left:100%;margin-left:-4px;margin-right:auto}#jstree-marker{position:absolute;top:0;left:0;margin:-5px 0 0;padding:0;border-right:0;border-top:5px solid transparent;border-bottom:5px solid transparent;border-left:5px solid;width:0;height:0;font-size:0;line-height:0}#jstree-dnd{line-height:16px;margin:0;padding:4px}#jstree-dnd .jstree-icon{display:inline-block;text-decoration:none;margin:0 2px 0 0;padding:0;width:16px;height:16px}#jstree-dnd .jstree-copy{display:inline-block;text-decoration:none;margin:0 2px;padding:0;width:16px;height:16px}#jstree-dnd .jstree-ok{background:green}#jstree-dnd .jstree-er{background:red}.jstree-default .jstree-node{background-color:transparent;min-height:24px;line-height:24px;margin-left:24px;min-width:24px;background-image:url(32px.png);background-position:-292px -4px;background-repeat:repeat-y}.jstree-default .jstree-icon{background-repeat:no-repeat;background-color:transparent;width:24px;height:24px;line-height:24px;background-image:url(32px.png)}.jstree-default .jstree-icon:empty{width:24px;height:24px;line-height:24px}.jstree-default .jstree-anchor{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;line-height:24px;height:24px}.jstree-default .jstree-anchor>.jstree-undetermined{background-position:-196px -4px}.jstree-default .jstree-anchor>.jstree-undetermined:hover{background-position:-196px -36px}.jstree-default .jstree-animated{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s}.jstree-default .jstree-wholerow{-webkit-transition:background-color .15s,box-shadow .15s;transition:background-color .15s,box-shadow .15s;box-sizing:border-box;height:24px}.jstree-default .jstree-context,.jstree-default .jstree-hovered{box-shadow:inset 0 0 1px #ccc}.jstree-default .jstree-clicked{background:#beebff;border-radius:2px;box-shadow:inset 0 0 1px #999}.jstree-default .jstree-no-icons .jstree-anchor>.jstree-themeicon{display:none}.jstree-default .jstree-disabled{background:0 0;color:#666}.jstree-default .jstree-disabled>.jstree-icon{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-disabled.jstree-hovered{background:0 0;box-shadow:none}.jstree-default .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default .jstree-search{font-style:italic;color:#8b0000;font-weight:700}.jstree-default .jstree-no-checkboxes .jstree-checkbox{display:none!important}.jstree-default>.jstree-striped{min-width:100%;display:inline-block;background:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAAkCAMAAAB/qqA+AAAABlBMVEUAAAAAAAClZ7nPAAAAAnRSTlMNAMM9s3UAAAAXSURBVHjajcEBAQAAAIKg/H/aCQZ70AUBjAATb6YPDgAAAABJRU5ErkJggg==) left top/auto 48px}.jstree-default>.jstree-wholerow-ul .jstree-clicked,.jstree-default>.jstree-wholerow-ul .jstree-hovered{background:0 0;box-shadow:none;border-radius:0}.jstree-default .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default .jstree-wholerow-clicked{background:#beebff;background:-webkit-gradient(linear,left top,left bottom,from(#beebff),to(#a8e4ff));background:linear-gradient(to bottom,#beebff 0,#a8e4ff 100%)}.jstree-default .jstree-last{background:0 0}.jstree-default .jstree-open>.jstree-ocl{background-position:-132px -4px}.jstree-default .jstree-closed>.jstree-ocl{background-position:-100px -4px}.jstree-default .jstree-leaf>.jstree-ocl{background-position:-68px -4px}.jstree-default .jstree-themeicon{background-position:-260px -4px}.jstree-default>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default>.jstree-no-dots .jstree-node{background:0 0}.jstree-default>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -4px}.jstree-default>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -4px}.jstree-default .jstree-checkbox{background-position:-164px -4px}.jstree-default .jstree-checkbox:hover{background-position:-164px -36px}.jstree-default .jstree-checked>.jstree-checkbox{background-position:-228px -4px}.jstree-default .jstree-checked>.jstree-checkbox:hover{background-position:-228px -36px}.jstree-default .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default .jstree-file{background:url(32px.png) -100px -68px no-repeat}.jstree-default .jstree-folder{background:url(32px.png) -260px -4px no-repeat}.jstree-default .jstree-ellipsis{overflow:hidden}.jstree-default .jstree-ellipsis .jstree-anchor{width:calc(100% - 29px);text-overflow:ellipsis;overflow:hidden}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked{background:0 0;box-shadow:none}.jstree-default.jstree-checkbox-no-clicked .jstree-clicked.jstree-hovered{background:#e7f4f9}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked{background:0 0}.jstree-default.jstree-checkbox-no-clicked>.jstree-wholerow-ul .jstree-wholerow-clicked.jstree-wholerow-hovered{background:#e7f4f9}.jstree-default.jstree-rtl .jstree-node{margin-right:24px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABgAAAACAQMAAAB49I5GAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMOBgAAGAAJMwQHdQAAAABJRU5ErkJggg==)}.jstree-default.jstree-rtl .jstree-last{background:0 0}.jstree-default.jstree-rtl .jstree-open>.jstree-ocl{background-position:-132px -36px}.jstree-default.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-100px -36px}.jstree-default.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-68px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-36px -36px}.jstree-default.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-4px -36px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-228px -4px}.jstree-default.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-228px -36px}#jstree-dnd.jstree-default{line-height:24px;padding:0 4px}#jstree-dnd.jstree-default .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-4px -68px}#jstree-dnd.jstree-default .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-36px -68px}#jstree-dnd.jstree-default i{background:0 0;width:24px;height:24px;line-height:24px}.jstree-default-small .jstree-node{min-height:18px;line-height:18px;margin-left:18px;min-width:18px;background-image:url(32px.png);background-position:-295px -7px;background-repeat:repeat-y}.jstree-default-small .jstree-anchor{line-height:18px;height:18px}.jstree-default-small .jstree-anchor>.jstree-undetermined{background-position:-199px -7px}.jstree-default-small .jstree-anchor>.jstree-undetermined:hover{background-position:-199px -39px}.jstree-default-small .jstree-icon{width:18px;height:18px;line-height:18px;background-image:url(32px.png)}.jstree-default-small .jstree-icon:empty{width:18px;height:18px;line-height:18px}.jstree-default-small .jstree-wholerow{height:18px}.jstree-default-small .jstree-last{background:0 0}.jstree-default-small .jstree-open>.jstree-ocl{background-position:-135px -7px}.jstree-default-small .jstree-closed>.jstree-ocl{background-position:-103px -7px}.jstree-default-small .jstree-leaf>.jstree-ocl{background-position:-71px -7px}.jstree-default-small .jstree-themeicon{background-position:-263px -7px}.jstree-default-small>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -7px}.jstree-default-small>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -7px}.jstree-default-small .jstree-disabled,.jstree-default-small .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-small .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-small .jstree-checkbox{background-position:-167px -7px}.jstree-default-small .jstree-checkbox:hover{background-position:-167px -39px}.jstree-default-small .jstree-checked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small .jstree-checked>.jstree-checkbox:hover{background-position:-231px -39px}.jstree-default-small .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-small>.jstree-striped{background-size:auto 36px}.jstree-default-small .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-small>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-small>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-small .jstree-file{background:url(32px.png) -103px -71px no-repeat}.jstree-default-small .jstree-folder{background:url(32px.png) -263px -7px no-repeat}.jstree-default-small .jstree-ellipsis{overflow:hidden}.jstree-default-small .jstree-ellipsis .jstree-anchor{width:calc(100% - 23px);text-overflow:ellipsis;overflow:hidden}.jstree-default-small.jstree-rtl .jstree-node{margin-right:18px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABIAAAACAQMAAABv1h6PAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjAAMHBgAAiABBI4gz9AAAAABJRU5ErkJggg==)}.jstree-default-small.jstree-rtl .jstree-last{background:0 0}.jstree-default-small.jstree-rtl .jstree-open>.jstree-ocl{background-position:-135px -39px}.jstree-default-small.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-103px -39px}.jstree-default-small.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-71px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-39px -39px}.jstree-default-small.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:-7px -39px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-231px -7px}.jstree-default-small.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-231px -39px}#jstree-dnd.jstree-default-small{line-height:18px;padding:0 4px}#jstree-dnd.jstree-default-small .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-7px -71px}#jstree-dnd.jstree-default-small .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-39px -71px}#jstree-dnd.jstree-default-small i{background:0 0;width:18px;height:18px;line-height:18px}.jstree-default-large .jstree-node{min-height:32px;line-height:32px;margin-left:32px;min-width:32px;background-image:url(32px.png);background-position:-288px 0;background-repeat:repeat-y}.jstree-default-large .jstree-anchor{line-height:32px;height:32px}.jstree-default-large .jstree-anchor>.jstree-undetermined{background-position:-192px 0}.jstree-default-large .jstree-anchor>.jstree-undetermined:hover{background-position:-192px -32px}.jstree-default-large .jstree-icon{width:32px;height:32px;line-height:32px;background-image:url(32px.png)}.jstree-default-large .jstree-icon:empty{width:32px;height:32px;line-height:32px}.jstree-default-large .jstree-wholerow{height:32px}.jstree-default-large .jstree-last{background:0 0}.jstree-default-large .jstree-open>.jstree-ocl{background-position:-128px 0}.jstree-default-large .jstree-closed>.jstree-ocl{background-position:-96px 0}.jstree-default-large .jstree-leaf>.jstree-ocl{background-position:-64px 0}.jstree-default-large .jstree-themeicon{background-position:-256px 0}.jstree-default-large>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px 0}.jstree-default-large>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 0}.jstree-default-large .jstree-disabled,.jstree-default-large .jstree-disabled.jstree-hovered{background:0 0}.jstree-default-large .jstree-disabled.jstree-clicked{background:#efefef}.jstree-default-large .jstree-checkbox{background-position:-160px 0}.jstree-default-large .jstree-checkbox:hover{background-position:-160px -32px}.jstree-default-large .jstree-checked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large .jstree-checked>.jstree-checkbox:hover{background-position:-224px -32px}.jstree-default-large .jstree-checkbox-disabled{opacity:.8;filter:url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg'><filter id='jstree-grayscale'><feColorMatrix type='matrix' values='0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0.3333 0.3333 0.3333 0 0 0 0 0 1 0'/></filter></svg>#jstree-grayscale\");filter:gray;-webkit-filter:grayscale(100%)}.jstree-default-large>.jstree-striped{background-size:auto 64px}.jstree-default-large .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-large>.jstree-container-ul .jstree-loading>.jstree-ocl{background:url(throbber.gif) center center no-repeat}.jstree-default-large>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-large .jstree-file{background:url(32px.png) -96px -64px no-repeat}.jstree-default-large .jstree-folder{background:url(32px.png) -256px 0 no-repeat}.jstree-default-large .jstree-ellipsis{overflow:hidden}.jstree-default-large .jstree-ellipsis .jstree-anchor{width:calc(100% - 37px);text-overflow:ellipsis;overflow:hidden}.jstree-default-large.jstree-rtl .jstree-node{margin-right:32px;background-position:100% 1px;background-repeat:repeat-y;background-image:url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAACAQMAAAAD0EyKAAAABlBMVEUAAAAdHRvEkCwcAAAAAXRSTlMAQObYZgAAAAxJREFUCNdjgIIGBgABCgCBvVLXcAAAAABJRU5ErkJggg==)}.jstree-default-large.jstree-rtl .jstree-last{background:0 0}.jstree-default-large.jstree-rtl .jstree-open>.jstree-ocl{background-position:-128px -32px}.jstree-default-large.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-96px -32px}.jstree-default-large.jstree-rtl .jstree-leaf>.jstree-ocl{background-position:-64px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-leaf>.jstree-ocl,.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-node{background:0 0}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-open>.jstree-ocl{background-position:-32px -32px}.jstree-default-large.jstree-rtl>.jstree-no-dots .jstree-closed>.jstree-ocl{background-position:0 -32px}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox{background-position:-224px 0}.jstree-default-large.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:-224px -32px}#jstree-dnd.jstree-default-large{line-height:32px;padding:0 4px}#jstree-dnd.jstree-default-large .jstree-ok{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:0 -64px}#jstree-dnd.jstree-default-large .jstree-er{background-image:url(32px.png);background-repeat:no-repeat;background-color:transparent;background-position:-32px -64px}#jstree-dnd.jstree-default-large i{background:0 0;width:32px;height:32px;line-height:32px}@media (max-width:768px){#jstree-dnd.jstree-dnd-responsive{line-height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}#jstree-dnd.jstree-dnd-responsive>i{background:0 0;width:40px;height:40px}#jstree-dnd.jstree-dnd-responsive>.jstree-ok{background-image:url(40px.png);background-position:0 -200px;background-size:120px 240px}#jstree-dnd.jstree-dnd-responsive>.jstree-er{background-image:url(40px.png);background-position:-40px -200px;background-size:120px 240px}#jstree-marker.jstree-dnd-responsive{border-left-width:10px;border-top-width:10px;border-bottom-width:10px;margin-top:-10px}.jstree-default-responsive .jstree-icon{width:40px;height:40px;line-height:40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-icon:empty{width:40px;height:40px;line-height:40px}.jstree-default-responsive .jstree-node{background:url(40px.png) -80px 0/120px 240px repeat-y;min-height:40px;line-height:40px;margin-left:40px;min-width:40px;white-space:nowrap}.jstree-default-responsive .jstree-node>.jstree-ocl{background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-leaf>.jstree-ocl{background:-40px -120px}.jstree-default-responsive .jstree-anchor{line-height:40px;height:40px;font-weight:700;font-size:1.1em;text-shadow:1px 1px #fff}.jstree-default-responsive .jstree-anchor>.jstree-undetermined,.jstree-default-responsive .jstree-anchor>.jstree-undetermined:hover{background-position:0 -120px}.jstree-default-responsive>.jstree-container-ul>.jstree-node{margin-left:0;margin-right:0}.jstree-default-responsive .jstree-ocl{background-size:120px 240px}.jstree-default-responsive .jstree-themeicon{background-position:-40px -40px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox{background-position:-40px -80px;background-image:url(40px.png);background-size:120px 240px}.jstree-default-responsive .jstree-checkbox:hover{background-position:-40px -80px}.jstree-default-responsive .jstree-open>.jstree-ocl{background-position:0 0!important}.jstree-default-responsive .jstree-closed>.jstree-ocl{background-position:0 -40px!important}.jstree-default-responsive .jstree-checked>.jstree-checkbox,.jstree-default-responsive .jstree-checked>.jstree-checkbox:hover{background-position:0 -80px}.jstree-default-responsive>.jstree-striped{background:0 0}.jstree-default-responsive .jstree-wholerow{border-top:1px solid rgba(255,255,255,.7);border-bottom:1px solid rgba(64,64,64,.2);background:#ebebeb;height:40px}.jstree-default-responsive .jstree-wholerow-hovered{background:#e7f4f9}.jstree-default-responsive .jstree-wholerow-clicked{background:#beebff}.jstree-default-responsive .jstree-children .jstree-last>.jstree-wholerow{box-shadow:inset 0 -6px 3px -5px #666}.jstree-default-responsive .jstree-children .jstree-open>.jstree-wholerow{box-shadow:inset 0 6px 3px -5px #666;border-top:0}.jstree-default-responsive .jstree-children .jstree-open+.jstree-open{box-shadow:none}.jstree-default-responsive .jstree-last{background:0 0}.jstree-default-responsive .jstree-last>.jstree-ocl{background-position:-40px -160px}.jstree-default-responsive .jstree-themeicon-custom{background-color:transparent;background-image:none;background-position:0 0}.jstree-default-responsive .jstree-file{background:url(40px.png) 0 -160px/120px 240px no-repeat}.jstree-default-responsive .jstree-folder{background:url(40px.png) -40px -40px/120px 240px no-repeat}.jstree-default-responsive.jstree-rtl .jstree-node{margin-left:0;margin-right:40px;background:0 0}.jstree-default-responsive.jstree-rtl .jstree-container-ul>.jstree-node{margin-right:0}.jstree-default-responsive.jstree-rtl .jstree-leaf>.jstree-ocl{background:0 0}.jstree-default-responsive.jstree-rtl .jstree-closed>.jstree-ocl{background-position:-40px 0!important}.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox,.jstree-default-responsive.jstree-checkbox-selection .jstree-clicked>.jstree-checkbox:hover{background-position:0 -80px}}.jstree-default .jstree-context,.jstree-default .jstree-hovered{background:#e7f4f9;border-radius:2px;box-shadow:inset 0 0 1px #ccc}"]
                }] }
    ];
    /** @nocollapse */
    TreeComponent.ctorParameters = function () { return [
        { type: OrgTreeService }
    ]; };
    TreeComponent.propDecorators = {
        treeRequest: [{ type: Input, args: ['treerequest',] }],
        topNode: [{ type: Input, args: ['topnode',] }],
        allowMultipleSelection: [{ type: Input, args: ['allowmultipleselection',] }],
        reload: [{ type: Input }],
        treeData: [{ type: Input }],
        treeDataChange: [{ type: Output }],
        resource: [{ type: Input }],
        action: [{ type: Output }],
        resultChange: [{ type: Output }],
        result: [{ type: Input }]
    };
    return TreeComponent;
}());
export { TreeComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidHJlZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RyZWUvdHJlZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFZLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUN4RixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDakUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBSXJIO0lBNENFLHVCQUFvQixNQUFzQjtRQUF0QixXQUFNLEdBQU4sTUFBTSxDQUFnQjtRQS9CMUMsY0FBUyxHQUFHLEVBQUUsQ0FBQztRQUdHLFlBQU8sR0FBRyxJQUFJLEtBQUssRUFBWSxDQUFDO1FBQ2pCLDJCQUFzQixHQUFHLEtBQUssQ0FBQztRQUN2RCxXQUFNLEdBQUcsS0FBSyxDQUFDO1FBRWQsbUJBQWMsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUU1RCxXQUFNLEdBQUcsSUFBSSxZQUFZLEVBQVcsQ0FBQztRQUcvQyxpQkFBWSxHQUNWLElBQUksWUFBWSxFQUE4QixDQUFDO1FBZWpELHVCQUFrQjs7OztRQUFHLFVBQUMsR0FBRyxJQUFPLENBQUMsRUFBQztRQUNsQyxzQkFBaUI7OztRQUFHLGNBQVEsQ0FBQyxFQUFDO0lBRzlCLENBQUM7SUFoQkQsc0JBQ0ksaUNBQU07Ozs7UUFEVjtZQUVFLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQztRQUMxQixDQUFDOzs7OztRQUdELFVBQVcsR0FBRztZQUNaLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO1lBQ3ZCLElBQUksQ0FBQyxZQUFZLENBQUMsSUFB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QUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLFNBQVMsQ0FBQzs7WUFDcEMsS0FBSyxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUMsS0FBSztJQUc3QixDQUFDOztnQkFsUkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxxQkFBcUI7b0JBQy9CLDRIQUFvQztvQkFFcEMsU0FBUyxFQUFFLENBQUM7NEJBQ1YsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozs0QkFBQyxjQUFNLE9BQUEsYUFBYSxFQUFiLENBQWEsRUFBQzs0QkFDNUMsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7Z0JBZFEsY0FBYzs7OzhCQW9CcEIsS0FBSyxTQUFDLGFBQWE7MEJBQ25CLEtBQUssU0FBQyxTQUFTO3lDQUNmLEtBQUssU0FBQyx3QkFBd0I7eUJBQzlCLEtBQUs7MkJBQ0wsS0FBSztpQ0FDTCxNQUFNOzJCQUNOLEtBQUs7eUJBQ0wsTUFBTTsrQkFFTixNQUFNO3lCQUtOLEtBQUs7O0lBd1BSLG9CQUFDO0NBQUEsQUFyUkQsSUFxUkM7U0EzUVksYUFBYTs7O0lBQ3hCLG9DQUF3Qzs7SUFFeEMsa0NBQWU7O0lBRWYsb0NBQTRDOztJQUM1QyxnQ0FBa0Q7O0lBQ2xELCtDQUFnRTs7SUFDaEUsK0JBQXdCOztJQUN4QixpQ0FBdUI7O0lBQ3ZCLHVDQUFzRTs7SUFDdEUsaUNBQTZDOztJQUM3QywrQkFBK0M7O0lBRS9DLHFDQUVpRDs7SUFlakQsMkNBQWtDOztJQUNsQywwQ0FBOEI7Ozs7O0lBRWxCLCtCQUE4QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEFjdGlvbiB9IGZyb20gJy4vLi4vZ3JpZC9ncmlkYWN0aW9uJztcclxuaW1wb3J0IHsgTkdfVkFMVUVfQUNDRVNTT1IsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgRUFjdGlvbiB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9yZ1RyZWVTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvb3JnLXRyZWUuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUcmVlTm9kZSB9IGZyb20gJy4vdHJlZS5pbnRlcmZhY2UnO1xyXG5kZWNsYXJlIHZhciAkOiBhbnk7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtb3JnLXRyZWUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi90cmVlLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90cmVlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBUcmVlQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFRyZWVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIHJlc3VsdFZhbHVlOiBUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPjtcclxuXHJcbiAgZXJyb3JUZXh0ID0gJyc7XHJcblxyXG4gIEBJbnB1dCgndHJlZXJlcXVlc3QnKSB0cmVlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCd0b3Bub2RlJykgdG9wTm9kZSA9IG5ldyBBcnJheTxUcmVlTm9kZT4oKTtcclxuICBASW5wdXQoJ2FsbG93bXVsdGlwbGVzZWxlY3Rpb24nKSBhbGxvd011bHRpcGxlU2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcmVsb2FkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdHJlZURhdGE6IGFueTtcclxuICBAT3V0cHV0KCkgdHJlZURhdGFDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+ID1cclxuICAgIG5ldyBFdmVudEVtaXR0ZXI8VHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT4+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2VGbiA9ICh2YWwpID0+IHsgfTtcclxuICByZWdpc3Rlck9uVG91Y2hGbiA9ICgpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBoZWxwZXI6IE9yZ1RyZWVTZXJ2aWNlKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpOiB2b2lkIHtcclxuICAgIHRoaXMucG9wdWxhdGVUcmVlKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAoY2hhbmdlcy5yZWxvYWQgIT09IHVuZGVmaW5lZCAmJiAoY2hhbmdlcy5yZWxvYWQuZmlyc3RDaGFuZ2UgfHxcclxuICAgICAgKGNoYW5nZXMucmVsb2FkLmN1cnJlbnRWYWx1ZSAhPT0gY2hhbmdlcy5yZWxvYWQucHJldmlvdXNWYWx1ZSkpKSB7XHJcbiAgICAgIGlmICh0aGlzLnJlbG9hZCkge1xyXG4gICAgICAgIHRoaXMucG9wdWxhdGVUcmVlKG51bGwsIG51bGwsIHsgcmVsb2FkOiB0cnVlIH0pO1xyXG4gICAgICAgIHRoaXMucmVsb2FkID0gZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIHBvcHVsYXRlVHJlZShsZXZlbD8sIHR5cGU/LCBjb25maWc/KSB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXRUcmVlTGlzdCh0aGlzLnRyZWVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGxldCB0b3BOb2RlID0gdGhpcy50b3BOb2RlO1xyXG4gICAgICB0b3BOb2RlWzBdLmNoaWxkcmVuID0gcmVzcG9uc2UuY2xpZW50O1xyXG4gICAgICB0aGlzLmVycm9yVGV4dCA9IHJlc3BvbnNlLmVycm9yVGV4dDtcclxuICAgICAgdGhpcy50cmVlRGF0YSA9IHJlc3BvbnNlO1xyXG4gICAgICB0aGlzLnRyZWVEYXRhQ2hhbmdlLmVtaXQocmVzcG9uc2UpO1xyXG4gICAgICB0aGlzLnRyZWVET00odG9wTm9kZSwgY29uZmlnKTtcclxuICAgICAgdGhpcy5hY3Rpb24uZW1pdChFQWN0aW9uLk9OUkVBRFkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIHRyZWVET00oZGF0YSwgY29uZmlnKSB7XHJcbiAgICBpZiAoY29uZmlnICYmIGNvbmZpZy5yZWxvYWQpIHtcclxuICAgICAgaWYgKCEkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKSkge1xyXG4gICAgICAgIHRoaXMuQ3JlYXRlVHJlZURPTShkYXRhKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBsZXQgc2VsZiA9IHRoaXM7XHJcbiAgICAgICAgJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuc2V0dGluZ3MuY29yZS5kYXRhID0gZnVuY3Rpb24gKG9iaiwgY2IpIHtcclxuICAgICAgICAgIGlmIChvYmouaWQgPT09ICcjJykge1xyXG4gICAgICAgICAgICBjYi5jYWxsKHRoaXMsIGRhdGEpO1xyXG4gICAgICAgICAgICAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKS5fZGF0YS5jb3JlLnN0YXRlLmNvcmUub3BlbiA9IFtdO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgLy8gdGhpcy5yZ2hDaGlsZE5vZGUucGFyZW50RnVuY0lkID0gb2JqLm9yaWdpbmFsLmlkO1xyXG4gICAgICAgICAgICBsZXQgcmVxdWVzdEk6IElSZXF1ZXN0ID0ge1xyXG4gICAgICAgICAgICAgIHVybDogb2JqLm9yaWdpbmFsLl9saW5rcy5jaGlsZHJlbi5ocmVmLFxyXG4gICAgICAgICAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbiAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIHNlbGYuaGVscGVyLmNoaWxkTm9kZUxpc3QocmVxdWVzdEkpLnN1YnNjcmliZSgoY2hpbGROb2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBjaGlsZE5vZGUpO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9O1xyXG4gICAgICAgICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKCkucmVmcmVzaCgpO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLkNyZWF0ZVRyZWVET00oZGF0YSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBDcmVhdGVUcmVlRE9NKGRhdGEpIHtcclxuICAgIHZhciBzZWxmID0gdGhpcztcclxuICAgICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKHtcclxuICAgICAgY29yZToge1xyXG4gICAgICAgIG11bHRpcGxlOiB0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24sXHJcbiAgICAgICAgZGF0YTogZnVuY3Rpb24gKG9iaiwgY2IpIHtcclxuICAgICAgICAgIGlmIChvYmouaWQgPT09ICcjJykge1xyXG4gICAgICAgICAgICBjYi5jYWxsKHRoaXMsIGRhdGEpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgbGV0IHJlcXVlc3RJOiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICB1cmw6IG9iai5vcmlnaW5hbC5fbGlua3MuY2hpbGRyZW4uaHJlZixcclxuICAgICAgICAgICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIHNlbGYuaGVscGVyLmNoaWxkTm9kZUxpc3QocmVxdWVzdEkpLnN1YnNjcmliZSgoY2hpbGROb2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBjaGlsZE5vZGUpO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIHRoZW1lczoge1xyXG4gICAgICAgIHRoZW1lOiAnY2xhc3NpYycsXHJcbiAgICAgICAgZG90czogdHJ1ZSxcclxuICAgICAgICBpY29uczogdHJ1ZVxyXG4gICAgICB9LFxyXG4gICAgICBwbHVnaW5zOiBbJ2NvbnRleHRtZW51JywgJ3RoZW1lcycsICdqc29uX2RhdGEnXSxcclxuICAgICAgY29udGV4dG1lbnU6IHtcclxuICAgICAgICBzZWxlY3Rfbm9kZTogZmFsc2UsXHJcbiAgICAgICAgaXRlbXM6IHRoaXMucmVwb3J0TWVudVxyXG4gICAgICB9XHJcblxyXG4gICAgfSk7XHJcblxyXG4gICAgJCgnI3RyZWVjb250YWluZXInKS5vbignY2hhbmdlZC5qc3RyZWUnLCAoZSwgbm9kZSkgPT4ge1xyXG4gICAgICBpZiAobm9kZS5hY3Rpb24gPT09ICdzZWxlY3Rfbm9kZScpIHtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IG5vZGUubm9kZS5vcmlnaW5hbCBhcyBUcmVlTm9kZTtcclxuICAgICAgICB0aGlzLmFjdGlvbi5lbWl0KEVBY3Rpb24uU0VMRUNUKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgJCgnI3RyZWVjb250YWluZXInKS5vbignY2xpY2snLCAnLmpzdHJlZS1kaXNhYmxlZCcsIChlLCBkYXRhKSA9PiB7XHJcbiAgICAgIGxldCBub2RlTW9kZWwgPSBuZXcgT2JqZWN0KCk7XHJcbiAgICAgIGNvbnN0IG5vZGVJZCA9IGUuY3VycmVudFRhcmdldC5pZC5zcGxpdCgnXycpWzBdO1xyXG4gICAgICBpZiAobm9kZUlkKSB7XHJcbiAgICAgICAgY29uc3QganN0cmVlRG9tTW9kZWwgPSAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKS5fbW9kZWwuZGF0YTtcclxuICAgICAgICBpZiAoanN0cmVlRG9tTW9kZWwpIHtcclxuICAgICAgICAgIG5vZGVNb2RlbCA9IGpzdHJlZURvbU1vZGVsW25vZGVJZF0ub3JpZ2luYWw7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAobm9kZU1vZGVsWydpZCddKSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSBub2RlTW9kZWwgYXMgVHJlZU5vZGU7XHJcbiAgICAgICAgdGhpcy5hY3Rpb24uZW1pdChFQWN0aW9uLlNFTEVDVCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuXHJcblxyXG4gICAgJCgnI3RyZWVjb250YWluZXInKS5vbignb3Blbl9ub2RlLmpzdHJlZScsIGZ1bmN0aW9uIChlLCBkYXRhKSB7XHJcbiAgICAgIGNvbnNvbGUubG9nKCdldmVudCcsIGUpO1xyXG4gICAgICBjb25zb2xlLmxvZygnZXZlbnQgZGF0YScsIGRhdGEpO1xyXG4gICAgICAvLyBvcmdoaWVyYXJjaHlTZXJ2aWNlLmdldFRyZWVEZXRhaWxzKCkudGhlbihmdW5jdGlvbiAocmVzcG9uc2UpIHtcclxuICAgICAgLy8gICAgICAgIGRhdGEuaW5zdGFuY2UuY3JlYXRlX25vZGUoZGF0YS5ub2RlLCBbeyBcImlkXCI6IDIsIFwidGV4dFwiOiBcIkNoaWxkIG5vZGUgMVwiLCBcImNoaWxkcmVuXCI6IHRydWUgfSx7IFwiaWRcIjogMywgXCJ0ZXh0XCI6IFwiQ2hpbGQgbm9kZSAyXCIgfV0pXHJcbiAgICAgIC8vICAgICAvLyBjYi5jYWxsKHRoaXMsXHJcbiAgICAgIC8vICAgICAvLyAgICAgWydSb290IDIyJywgJ1Jvb3QgMiddKTtcclxuICAgICAgLy8gfSlcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVwb3J0TWVudShub2RlKSB7XHJcbiAgICAvLyBidWlsZCB5b3VyIG1lbnUgZGVwZW5kaW5nIG9uIG5vZGUgaWRcclxuICAgIHJldHVybiB7XHJcbiAgICAgIGNyZWF0ZUl0ZW06IHtcclxuICAgICAgICBsYWJlbDogJ0V4cGFuZCcsXHJcbiAgICAgICAgLy8gXCJhY3Rpb25cIjogZnVuY3Rpb24gKG9iaikgeyBhbGVydChvYmoudGV4dCgpKSB9LFxyXG4gICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICBzdWJtZW51OiB7XHJcbiAgICAgICAgICBjb21wYW55OiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnQ29tYXBueScsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKTsgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ0NPJywgdGV4dDogJ0NvbXBhbnknLCBpZDogMTAwNiwgbGV2ZWw6IDIgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICBvcGVyYXRpb246IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdPcGVyYXRpb24nLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSkgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ08nLCB0ZXh0OiAnT3BlcmF0aW9uJywgaWQ6IDEwMDcsIGxldmVsOiAzIH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgcmVnaW9uOiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnUmVnaW9uJyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpIH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdSJywgdGV4dDogJ1JlZ2lvbicsIGlkOiAxMDA4LCBsZXZlbDogNCB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIGRpdmlzaW9uOiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnRGl2aXNpb24nLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSkgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ0QnLCB0ZXh0OiAnRGl2aXNpb24nLCBpZDogMTAwOSwgbGV2ZWw6IDUgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICBsb2NhdGlvbjoge1xyXG4gICAgICAgICAgICBsYWJlbDogJ0xvY2F0aW9uJyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpIH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdMJywgdGV4dDogJ0xvY2F0aW9uJywgaWQ6IDEwMTAsIGxldmVsOiA2IH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgZmFjaWxpdHk6IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdGYWNpbGl0eScsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKTsgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ0YnLCB0ZXh0OiAnRmFjaWxpdHknLCBpZDogMTAxMSwgbGV2ZWw6IDcgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICBkZXBhcnRtZW50OiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnRGVwYXJ0bWVudCcsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKSB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnRFQnLCB0ZXh0OiAnRGVwYXJ0bWVudCcsIGlkOiAxMDEyLCBsZXZlbDogOCB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFRyZWVOb2RlKG5vZGUpIHtcclxuICAgIGxldCBpbnN0ID0gJC5qc3RyZWUucmVmZXJlbmNlKG5vZGUucmVmZXJlbmNlKVxyXG4gICAgICAsIGl0ZW0gPSBpbnN0LmdldF9ub2RlKG5vZGUucmVmZXJlbmNlKVxyXG4gICAgICAsIGxldmVsID0gbm9kZS5pdGVtLmxldmVsXHJcbiAgfVxyXG5cclxuICBkaXNhYmxlTm9kZUxldmVsKG5vZGUpIHtcclxuICAgIHZhciBpbnN0ID0gJC5qc3RyZWUucmVmZXJlbmNlKG5vZGUucmVmZXJlbmNlKVxyXG4gICAgICAsIGl0ZW0gPSBpbnN0LmdldF9ub2RlKG5vZGUucmVmZXJlbmNlKVxyXG4gICAgICAsIGxldmVsID0gbm9kZS5pdGVtLmxldmVsXHJcblxyXG5cclxuICB9XHJcblxyXG5cclxufVxyXG4iXX0=