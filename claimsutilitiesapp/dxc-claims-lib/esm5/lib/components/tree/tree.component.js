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
                if (this.allowCheckbox == true)
                    $('#treecontainer').jstree('destroy');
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
        function (e, node) {
            if (_this.allowCheckbox != true) {
                if (node.action === 'select_node') {
                    _this.result = (/** @type {?} */ (node.node.original));
                    _this.action.emit(EAction.SELECT);
                }
            }
        }));
        $('#treecontainer').on('click', '.jstree-disabled', (/**
         * @param {?} e
         * @param {?} data
         * @return {?}
         */
        function (e, data) {
            if (_this.allowCheckbox != true) {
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
        function (e, data) {
            if (_this.allowMultipleSelection == true) {
                _this.result = [];
                /** @type {?} */
                var selectedNodes = $('#treecontainer').jstree(true).get_checked();
                selectedNodes.forEach((/**
                 * @param {?} element
                 * @return {?}
                 */
                function (element) {
                    ((/** @type {?} */ (_this.result))).push((/** @type {?} */ ($('#treecontainer').jstree(true)._model.data[element].original)));
                }));
            }
            else {
                if (data.node.state.checked)
                    _this.result = (/** @type {?} */ (data.node.original));
                else
                    _this.result = (/** @type {?} */ ({}));
                _this.action.emit(EAction.CHECKED);
            }
        }));
    };
    /**
     * @return {?}
     */
    TreeComponent.prototype.getPlugins = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var plugins = ['contextmenu', 'themes', 'json_data'];
        if (this.allowCheckbox == true) {
            plugins.push("checkbox");
        }
        return plugins;
    };
    /**
     * @return {?}
     */
    TreeComponent.prototype.getCheckboxProperties = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var properties = {};
        if (this.allowCheckbox == true && this.checkboxProperty != null && Object.keys(this.checkboxProperty).length > 0) {
            Object.assign(properties, this.checkboxProperty);
        }
        return properties;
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
        allowCheckbox: [{ type: Input }],
        checkboxProperty: [{ type: Input }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidHJlZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RyZWUvdHJlZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFZLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUN4RixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDakUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBSXJIO0lBa0RFLHVCQUFvQixNQUFzQjtRQUF0QixXQUFNLEdBQU4sTUFBTSxDQUFnQjtRQXJDMUMsY0FBUyxHQUFHLEVBQUUsQ0FBQztRQUdHLFlBQU8sR0FBRyxJQUFJLEtBQUssRUFBWSxDQUFDO1FBQ2pCLDJCQUFzQixHQUFHLEtBQUssQ0FBQztRQUN2RCxXQUFNLEdBQUcsS0FBSyxDQUFDO1FBQ2Ysa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIscUJBQWdCLEdBQWlCO1lBQ3hDLFdBQVcsRUFBRSxLQUFLO1lBQ2xCLFVBQVUsRUFBRSxLQUFLO1lBQ2pCLGFBQWEsRUFBRSxLQUFLO1NBQ3JCLENBQUM7UUFFUSxtQkFBYyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVELFdBQU0sR0FBRyxJQUFJLFlBQVksRUFBVyxDQUFDO1FBRy9DLGlCQUFZLEdBQ1YsSUFBSSxZQUFZLEVBQThCLENBQUM7UUFlakQsdUJBQWtCOzs7O1FBQUcsVUFBQyxHQUFHLElBQU8sQ0FBQyxFQUFDO1FBQ2xDLHNCQUFpQjs7O1FBQUcsY0FBUSxDQUFDLEVBQUM7SUFHOUIsQ0FBQztJQWhCRCxzQkFDSSxpQ0FBTTs7OztRQURWO1lBRUUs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QyxLQUFLLEVBQUUsSUFBSTt5QkFDWixDQUFDOztpQkFDSDs7OztnQkFkUSxjQUFjOzs7OEJBb0JwQixLQUFLLFNBQUMsYUFBYTswQkFDbkIsS0FBSyxTQUFDLFNBQVM7eUNBQ2YsS0FBSyxTQUFDLHdCQUF3Qjt5QkFDOUIsS0FBSztnQ0FDTCxLQUFLO21DQUNMLEtBQUs7MkJBS0wsS0FBSztpQ0FDTCxNQUFNOzJCQUNOLEtBQUs7eUJBQ0wsTUFBTTsrQkFFTixNQUFNO3lCQUtOLEtBQUs7O0lBNFJSLG9CQUFDO0NBQUEsQUEvVEQsSUErVEM7U0FyVFksYUFBYTs7O0lBQ3hCLG9DQUF3Qzs7SUFFeEMsa0NBQWU7O0lBRWYsb0NBQTRDOztJQUM1QyxnQ0FBa0Q7O0lBQ2xELCtDQUFnRTs7SUFDaEUsK0JBQXdCOztJQUN4QixzQ0FBK0I7O0lBQy9CLHlDQUlFOztJQUNGLGlDQUF1Qjs7SUFDdkIsdUNBQXNFOztJQUN0RSxpQ0FBNkM7O0lBQzdDLCtCQUErQzs7SUFFL0MscUNBRWlEOztJQWVqRCwyQ0FBa0M7O0lBQ2xDLDBDQUE4Qjs7Ozs7SUFFbEIsK0JBQThCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQWN0aW9uIH0gZnJvbSAnLi8uLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQgeyBOR19WQUxVRV9BQ0NFU1NPUiwgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCBFQWN0aW9uIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgT3JnVHJlZVNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9vcmctdHJlZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRyZWVOb2RlLCBDaGVja2JveFByb3AgfSBmcm9tICcuL3RyZWUuaW50ZXJmYWNlJztcclxuZGVjbGFyZSB2YXIgJDogYW55O1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLW9yZy10cmVlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdHJlZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdHJlZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVHJlZUNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUcmVlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICByZXN1bHRWYWx1ZTogVHJlZU5vZGUgfCBBcnJheTxUcmVlTm9kZT47XHJcblxyXG4gIGVycm9yVGV4dCA9ICcnO1xyXG5cclxuICBASW5wdXQoJ3RyZWVyZXF1ZXN0JykgdHJlZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndG9wbm9kZScpIHRvcE5vZGUgPSBuZXcgQXJyYXk8VHJlZU5vZGU+KCk7XHJcbiAgQElucHV0KCdhbGxvd211bHRpcGxlc2VsZWN0aW9uJykgYWxsb3dNdWx0aXBsZVNlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHJlbG9hZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGFsbG93Q2hlY2tib3ggPSBmYWxzZTtcclxuICBASW5wdXQoKSBjaGVja2JveFByb3BlcnR5OiBDaGVja2JveFByb3AgPSB7XHJcbiAgICB0aHJlZV9zdGF0ZTogZmFsc2UsXHJcbiAgICB3aG9sZV9ub2RlOiBmYWxzZSxcclxuICAgIHRpZV9zZWxlY3Rpb246IGZhbHNlXHJcbiAgfTtcclxuICBASW5wdXQoKSB0cmVlRGF0YTogYW55O1xyXG4gIEBPdXRwdXQoKSB0cmVlRGF0YUNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG5cclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4gPVxyXG4gICAgbmV3IEV2ZW50RW1pdHRlcjxUcmVlTm9kZSB8IEFycmF5PFRyZWVOb2RlPj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgIHRoaXMucmVnaXN0ZXJPbkNoYW5nZUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbCkgPT4geyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGhlbHBlcjogT3JnVHJlZVNlcnZpY2UpIHtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5wb3B1bGF0ZVRyZWUoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmIChjaGFuZ2VzLnJlbG9hZCAhPT0gdW5kZWZpbmVkICYmIChjaGFuZ2VzLnJlbG9hZC5maXJzdENoYW5nZSB8fFxyXG4gICAgICAoY2hhbmdlcy5yZWxvYWQuY3VycmVudFZhbHVlICE9PSBjaGFuZ2VzLnJlbG9hZC5wcmV2aW91c1ZhbHVlKSkpIHtcclxuICAgICAgaWYgKHRoaXMucmVsb2FkKSB7XHJcbiAgICAgICAgaWYodGhpcy5hbGxvd0NoZWNrYm94ID09IHRydWUpXHJcbiAgICAgICAgICAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSgnZGVzdHJveScpO1xyXG4gICAgICAgIHRoaXMucG9wdWxhdGVUcmVlKG51bGwsIG51bGwsIHsgcmVsb2FkOiB0cnVlIH0pO1xyXG4gICAgICAgIHRoaXMucmVsb2FkID0gZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIHBvcHVsYXRlVHJlZShsZXZlbD8sIHR5cGU/LCBjb25maWc/KSB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXRUcmVlTGlzdCh0aGlzLnRyZWVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGxldCB0b3BOb2RlID0gdGhpcy50b3BOb2RlO1xyXG4gICAgICB0b3BOb2RlWzBdLmNoaWxkcmVuID0gcmVzcG9uc2UuY2xpZW50O1xyXG4gICAgICB0aGlzLmVycm9yVGV4dCA9IHJlc3BvbnNlLmVycm9yVGV4dDtcclxuICAgICAgdGhpcy50cmVlRGF0YSA9IHJlc3BvbnNlO1xyXG4gICAgICB0aGlzLnRyZWVEYXRhQ2hhbmdlLmVtaXQocmVzcG9uc2UpO1xyXG4gICAgICB0aGlzLnRyZWVET00odG9wTm9kZSwgY29uZmlnKTtcclxuICAgICAgdGhpcy5hY3Rpb24uZW1pdChFQWN0aW9uLk9OUkVBRFkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIHRyZWVET00oZGF0YSwgY29uZmlnKSB7XHJcbiAgICBpZiAoY29uZmlnICYmIGNvbmZpZy5yZWxvYWQpIHtcclxuICAgICAgaWYgKCEkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKSkge1xyXG4gICAgICAgIHRoaXMuQ3JlYXRlVHJlZURPTShkYXRhKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBsZXQgc2VsZiA9IHRoaXM7XHJcbiAgICAgICAgJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuc2V0dGluZ3MuY29yZS5kYXRhID0gZnVuY3Rpb24gKG9iaiwgY2IpIHtcclxuICAgICAgICAgIGlmIChvYmouaWQgPT09ICcjJykge1xyXG4gICAgICAgICAgICBjYi5jYWxsKHRoaXMsIGRhdGEpO1xyXG4gICAgICAgICAgICAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKS5fZGF0YS5jb3JlLnN0YXRlLmNvcmUub3BlbiA9IFtdO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgLy8gdGhpcy5yZ2hDaGlsZE5vZGUucGFyZW50RnVuY0lkID0gb2JqLm9yaWdpbmFsLmlkO1xyXG4gICAgICAgICAgICBsZXQgcmVxdWVzdEk6IElSZXF1ZXN0ID0ge1xyXG4gICAgICAgICAgICAgIHVybDogb2JqLm9yaWdpbmFsLl9saW5rcy5jaGlsZHJlbi5ocmVmLFxyXG4gICAgICAgICAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbiAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIHNlbGYuaGVscGVyLmNoaWxkTm9kZUxpc3QocmVxdWVzdEkpLnN1YnNjcmliZSgoY2hpbGROb2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBjaGlsZE5vZGUpO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9O1xyXG4gICAgICAgICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKCkucmVmcmVzaCgpO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLkNyZWF0ZVRyZWVET00oZGF0YSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBDcmVhdGVUcmVlRE9NKGRhdGEpIHtcclxuICAgIHZhciBzZWxmID0gdGhpcztcclxuICAgICQoJyN0cmVlY29udGFpbmVyJykuanN0cmVlKHtcclxuICAgICAgY29yZToge1xyXG4gICAgICAgIG11bHRpcGxlOiB0aGlzLmFsbG93TXVsdGlwbGVTZWxlY3Rpb24sXHJcbiAgICAgICAgZGF0YTogZnVuY3Rpb24gKG9iaiwgY2IpIHtcclxuICAgICAgICAgIGlmIChvYmouaWQgPT09ICcjJykge1xyXG4gICAgICAgICAgICBjYi5jYWxsKHRoaXMsIGRhdGEpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgbGV0IHJlcXVlc3RJOiBJUmVxdWVzdCA9IHtcclxuICAgICAgICAgICAgICB1cmw6IG9iai5vcmlnaW5hbC5fbGlua3MuY2hpbGRyZW4uaHJlZixcclxuICAgICAgICAgICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIHNlbGYuaGVscGVyLmNoaWxkTm9kZUxpc3QocmVxdWVzdEkpLnN1YnNjcmliZSgoY2hpbGROb2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgY2IuY2FsbCh0aGlzLCBjaGlsZE5vZGUpO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIHRoZW1lczoge1xyXG4gICAgICAgIHRoZW1lOiAnY2xhc3NpYycsXHJcbiAgICAgICAgZG90czogdHJ1ZSxcclxuICAgICAgICBpY29uczogdHJ1ZVxyXG4gICAgICB9LFxyXG4gICAgICBjaGVja2JveDogdGhpcy5nZXRDaGVja2JveFByb3BlcnRpZXMoKSxcclxuICAgICAgcGx1Z2luczogdGhpcy5nZXRQbHVnaW5zKCksXHJcbiAgICAgIGNvbnRleHRtZW51OiB7XHJcbiAgICAgICAgc2VsZWN0X25vZGU6IGZhbHNlLFxyXG4gICAgICAgIGl0ZW1zOiB0aGlzLnJlcG9ydE1lbnVcclxuICAgICAgfVxyXG5cclxuICAgIH0pO1xyXG5cclxuICAgICQoJyN0cmVlY29udGFpbmVyJykub24oJ2NoYW5nZWQuanN0cmVlJywgKGUsIG5vZGUpID0+IHtcclxuICAgICAgaWYgKHRoaXMuYWxsb3dDaGVja2JveCAhPSB0cnVlKSB7XHJcbiAgICAgICAgaWYgKG5vZGUuYWN0aW9uID09PSAnc2VsZWN0X25vZGUnKSB7XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdCA9IG5vZGUubm9kZS5vcmlnaW5hbCBhcyBUcmVlTm9kZTtcclxuICAgICAgICAgIHRoaXMuYWN0aW9uLmVtaXQoRUFjdGlvbi5TRUxFQ1QpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgJCgnI3RyZWVjb250YWluZXInKS5vbignY2xpY2snLCAnLmpzdHJlZS1kaXNhYmxlZCcsIChlLCBkYXRhKSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmFsbG93Q2hlY2tib3ggIT0gdHJ1ZSkge1xyXG4gICAgICAgIGxldCBub2RlTW9kZWwgPSBuZXcgT2JqZWN0KCk7XHJcbiAgICAgICAgY29uc3Qgbm9kZUlkID0gZS5jdXJyZW50VGFyZ2V0LmlkLnNwbGl0KCdfJylbMF07XHJcbiAgICAgICAgaWYgKG5vZGVJZCkge1xyXG4gICAgICAgICAgY29uc3QganN0cmVlRG9tTW9kZWwgPSAkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKS5fbW9kZWwuZGF0YTtcclxuICAgICAgICAgIGlmIChqc3RyZWVEb21Nb2RlbCkge1xyXG4gICAgICAgICAgICBub2RlTW9kZWwgPSBqc3RyZWVEb21Nb2RlbFtub2RlSWRdLm9yaWdpbmFsO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKG5vZGVNb2RlbFsnaWQnXSkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSBub2RlTW9kZWwgYXMgVHJlZU5vZGU7XHJcbiAgICAgICAgICB0aGlzLmFjdGlvbi5lbWl0KEVBY3Rpb24uU0VMRUNUKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgICQoJyN0cmVlY29udGFpbmVyJykub24oJ29wZW5fbm9kZS5qc3RyZWUnLCBmdW5jdGlvbiAoZSwgZGF0YSkge1xyXG4gICAgICBjb25zb2xlLmxvZygnZXZlbnQnLCBlKTtcclxuICAgICAgY29uc29sZS5sb2coJ2V2ZW50IGRhdGEnLCBkYXRhKTtcclxuICAgICAgLy8gb3JnaGllcmFyY2h5U2VydmljZS5nZXRUcmVlRGV0YWlscygpLnRoZW4oZnVuY3Rpb24gKHJlc3BvbnNlKSB7XHJcbiAgICAgIC8vICAgICAgICBkYXRhLmluc3RhbmNlLmNyZWF0ZV9ub2RlKGRhdGEubm9kZSwgW3sgXCJpZFwiOiAyLCBcInRleHRcIjogXCJDaGlsZCBub2RlIDFcIiwgXCJjaGlsZHJlblwiOiB0cnVlIH0seyBcImlkXCI6IDMsIFwidGV4dFwiOiBcIkNoaWxkIG5vZGUgMlwiIH1dKVxyXG4gICAgICAvLyAgICAgLy8gY2IuY2FsbCh0aGlzLFxyXG4gICAgICAvLyAgICAgLy8gICAgIFsnUm9vdCAyMicsICdSb290IDInXSk7XHJcbiAgICAgIC8vIH0pXHJcbiAgICB9KTtcclxuXHJcbiAgICAkKCcjdHJlZWNvbnRhaW5lcicpLm9uKFwiY2hlY2tfbm9kZS5qc3RyZWUgdW5jaGVja19ub2RlLmpzdHJlZVwiLCAoZSwgZGF0YSkgPT4ge1xyXG4gICAgICBpZiAodGhpcy5hbGxvd011bHRpcGxlU2VsZWN0aW9uID09IHRydWUpIHtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IFtdO1xyXG4gICAgICAgIGxldCBzZWxlY3RlZE5vZGVzID0gJCgnI3RyZWVjb250YWluZXInKS5qc3RyZWUodHJ1ZSkuZ2V0X2NoZWNrZWQoKTtcclxuICAgICAgICBzZWxlY3RlZE5vZGVzLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAodGhpcy5yZXN1bHQgYXMgVHJlZU5vZGVbXSkucHVzaCgkKCcjdHJlZWNvbnRhaW5lcicpLmpzdHJlZSh0cnVlKS5fbW9kZWwuZGF0YVtlbGVtZW50XS5vcmlnaW5hbCBhcyBUcmVlTm9kZSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgaWYgKGRhdGEubm9kZS5zdGF0ZS5jaGVja2VkKVxyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSBkYXRhLm5vZGUub3JpZ2luYWwgYXMgVHJlZU5vZGU7XHJcbiAgICAgICAgZWxzZVxyXG4gICAgICAgICAgdGhpcy5yZXN1bHQgPSB7fSBhcyBUcmVlTm9kZTtcclxuICAgICAgICB0aGlzLmFjdGlvbi5lbWl0KEVBY3Rpb24uQ0hFQ0tFRCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0UGx1Z2lucygpIHtcclxuICAgIGxldCBwbHVnaW5zID0gWydjb250ZXh0bWVudScsICd0aGVtZXMnLCAnanNvbl9kYXRhJ107XHJcbiAgICBpZiAodGhpcy5hbGxvd0NoZWNrYm94ID09IHRydWUpIHtcclxuICAgICAgcGx1Z2lucy5wdXNoKFwiY2hlY2tib3hcIik7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcGx1Z2lucztcclxuICB9XHJcblxyXG4gIGdldENoZWNrYm94UHJvcGVydGllcygpIHtcclxuICAgIGxldCBwcm9wZXJ0aWVzID0ge307XHJcbiAgICBpZiAodGhpcy5hbGxvd0NoZWNrYm94ID09IHRydWUgJiYgdGhpcy5jaGVja2JveFByb3BlcnR5ICE9IG51bGwgJiYgT2JqZWN0LmtleXModGhpcy5jaGVja2JveFByb3BlcnR5KS5sZW5ndGggPiAwKSB7XHJcbiAgICAgIE9iamVjdC5hc3NpZ24ocHJvcGVydGllcywgdGhpcy5jaGVja2JveFByb3BlcnR5KTtcclxuICAgIH1cclxuICAgIHJldHVybiBwcm9wZXJ0aWVzO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uQ2hhbmdlRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVnaXN0ZXJPblRvdWNoRm4gPSBmbjtcclxuICB9XHJcblxyXG4gIHJlcG9ydE1lbnUobm9kZSkge1xyXG4gICAgLy8gYnVpbGQgeW91ciBtZW51IGRlcGVuZGluZyBvbiBub2RlIGlkXHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBjcmVhdGVJdGVtOiB7XHJcbiAgICAgICAgbGFiZWw6ICdFeHBhbmQnLFxyXG4gICAgICAgIC8vIFwiYWN0aW9uXCI6IGZ1bmN0aW9uIChvYmopIHsgYWxlcnQob2JqLnRleHQoKSkgfSxcclxuICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgc3VibWVudToge1xyXG4gICAgICAgICAgY29tcGFueToge1xyXG4gICAgICAgICAgICBsYWJlbDogJ0NvbWFwbnknLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSk7IH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdDTycsIHRleHQ6ICdDb21wYW55JywgaWQ6IDEwMDYsIGxldmVsOiAyIH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgb3BlcmF0aW9uOiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnT3BlcmF0aW9uJyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpIH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdPJywgdGV4dDogJ09wZXJhdGlvbicsIGlkOiAxMDA3LCBsZXZlbDogMyB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIHJlZ2lvbjoge1xyXG4gICAgICAgICAgICBsYWJlbDogJ1JlZ2lvbicsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKSB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnUicsIHRleHQ6ICdSZWdpb24nLCBpZDogMTAwOCwgbGV2ZWw6IDQgfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICBkaXZpc2lvbjoge1xyXG4gICAgICAgICAgICBsYWJlbDogJ0RpdmlzaW9uJyxcclxuICAgICAgICAgICAgYWN0aW9uOiAobm9kZSkgPT4geyB0aGlzLmV4cGFuZFRyZWVOb2RlKG5vZGUpIH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdEJywgdGV4dDogJ0RpdmlzaW9uJywgaWQ6IDEwMDksIGxldmVsOiA1IH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgbG9jYXRpb246IHtcclxuICAgICAgICAgICAgbGFiZWw6ICdMb2NhdGlvbicsXHJcbiAgICAgICAgICAgIGFjdGlvbjogKG5vZGUpID0+IHsgdGhpcy5leHBhbmRUcmVlTm9kZShub2RlKSB9LFxyXG4gICAgICAgICAgICBfY2xhc3M6ICdjbGFzcycsXHJcbiAgICAgICAgICAgIGxldmVsOiB7IHZhbHVlOiAnTCcsIHRleHQ6ICdMb2NhdGlvbicsIGlkOiAxMDEwLCBsZXZlbDogNiB9LFxyXG4gICAgICAgICAgICBfZGlzYWJsZWQ6IChub2RlKSA9PiB7XHJcbiAgICAgICAgICAgICAgcmV0dXJuIHRoaXMuZGlzYWJsZU5vZGVMZXZlbChub2RlKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSxcclxuICAgICAgICAgIGZhY2lsaXR5OiB7XHJcbiAgICAgICAgICAgIGxhYmVsOiAnRmFjaWxpdHknLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSk7IH0sXHJcbiAgICAgICAgICAgIF9jbGFzczogJ2NsYXNzJyxcclxuICAgICAgICAgICAgbGV2ZWw6IHsgdmFsdWU6ICdGJywgdGV4dDogJ0ZhY2lsaXR5JywgaWQ6IDEwMTEsIGxldmVsOiA3IH0sXHJcbiAgICAgICAgICAgIF9kaXNhYmxlZDogKG5vZGUpID0+IHtcclxuICAgICAgICAgICAgICByZXR1cm4gdGhpcy5kaXNhYmxlTm9kZUxldmVsKG5vZGUpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgZGVwYXJ0bWVudDoge1xyXG4gICAgICAgICAgICBsYWJlbDogJ0RlcGFydG1lbnQnLFxyXG4gICAgICAgICAgICBhY3Rpb246IChub2RlKSA9PiB7IHRoaXMuZXhwYW5kVHJlZU5vZGUobm9kZSkgfSxcclxuICAgICAgICAgICAgX2NsYXNzOiAnY2xhc3MnLFxyXG4gICAgICAgICAgICBsZXZlbDogeyB2YWx1ZTogJ0RUJywgdGV4dDogJ0RlcGFydG1lbnQnLCBpZDogMTAxMiwgbGV2ZWw6IDggfSxcclxuICAgICAgICAgICAgX2Rpc2FibGVkOiAobm9kZSkgPT4ge1xyXG4gICAgICAgICAgICAgIHJldHVybiB0aGlzLmRpc2FibGVOb2RlTGV2ZWwobm9kZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBleHBhbmRUcmVlTm9kZShub2RlKSB7XHJcbiAgICBsZXQgaW5zdCA9ICQuanN0cmVlLnJlZmVyZW5jZShub2RlLnJlZmVyZW5jZSlcclxuICAgICAgLCBpdGVtID0gaW5zdC5nZXRfbm9kZShub2RlLnJlZmVyZW5jZSlcclxuICAgICAgLCBsZXZlbCA9IG5vZGUuaXRlbS5sZXZlbFxyXG4gIH1cclxuXHJcbiAgZGlzYWJsZU5vZGVMZXZlbChub2RlKSB7XHJcbiAgICB2YXIgaW5zdCA9ICQuanN0cmVlLnJlZmVyZW5jZShub2RlLnJlZmVyZW5jZSlcclxuICAgICAgLCBpdGVtID0gaW5zdC5nZXRfbm9kZShub2RlLnJlZmVyZW5jZSlcclxuICAgICAgLCBsZXZlbCA9IG5vZGUuaXRlbS5sZXZlbFxyXG5cclxuXHJcbiAgfVxyXG5cclxuXHJcbn1cclxuIl19