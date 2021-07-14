(function () {
  var _templateObject, _templateObject2, _templateObject3, _templateObject4, _templateObject5, _templateObject6, _templateObject7, _templateObject8, _templateObject9, _templateObject10, _templateObject11, _templateObject12, _templateObject13, _templateObject14, _templateObject15, _templateObject16, _templateObject17, _templateObject18, _templateObject19, _templateObject20, _templateObject21, _templateObject22, _templateObject23;

  function _taggedTemplateLiteral(strings, raw) { if (!raw) { raw = strings.slice(0); } return Object.freeze(Object.defineProperties(strings, { raw: { value: Object.freeze(raw) } })); }

  function _classCallCheck(instance, Constructor) { if (!(instance instanceof Constructor)) { throw new TypeError("Cannot call a class as a function"); } }

  function _defineProperties(target, props) { for (var i = 0; i < props.length; i++) { var descriptor = props[i]; descriptor.enumerable = descriptor.enumerable || false; descriptor.configurable = true; if ("value" in descriptor) descriptor.writable = true; Object.defineProperty(target, descriptor.key, descriptor); } }

  function _createClass(Constructor, protoProps, staticProps) { if (protoProps) _defineProperties(Constructor.prototype, protoProps); if (staticProps) _defineProperties(Constructor, staticProps); return Constructor; }

  (window["webpackJsonp"] = window["webpackJsonp"] || []).push([["main"], {
    /***/
    "+o70":
    /*!****************************************************!*\
      !*** ./src/app/pages/upload/upload.component.scss ***!
      \****************************************************/

    /*! exports provided: default */

    /***/
    function o70(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3VwbG9hZC91cGxvYWQuY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "/Ta7":
    /*!*******************************************************!*\
      !*** ./src/app/pages/slider/slider-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: SliderInfoComponent */

    /***/
    function Ta7(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "SliderInfoComponent", function () {
        return SliderInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_slider_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./slider-info.component.html */
      "dSMj");
      /* harmony import */


      var _slider_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./slider-info.component.scss */
      "10WL");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var SliderInfoComponent = /*#__PURE__*/function () {
        function SliderInfoComponent() {
          _classCallCheck(this, SliderInfoComponent);

          this.value = 0;
        }

        _createClass(SliderInfoComponent, [{
          key: "onChange",
          value: function onChange(value) {
            this.value = value;
            console.log(value);
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(value) {
            console.log('uncontrolled: ' + value);
          }
        }, {
          key: "onDragEnd",
          value: function onDragEnd(value) {
            console.log('dragEnd: ' + value);
          }
        }]);

        return SliderInfoComponent;
      }();

      SliderInfoComponent.ctorParameters = function () {
        return [];
      };

      SliderInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'slider-info',
        template: _raw_loader_slider_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_slider_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], SliderInfoComponent);
      /***/
    },

    /***/
    "/oUU":
    /*!***************************************!*\
      !*** ../dxc-ngx-cdk/src/lib/utils.ts ***!
      \***************************************/

    /*! exports provided: CssUtils */

    /***/
    function oUU(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "CssUtils", function () {
        return CssUtils;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var emotion__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! emotion */
      "qzvP");
      /* harmony import */


      var _variables__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./variables */
      "5g7W");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var CssUtils = /*#__PURE__*/function () {
        function CssUtils() {
          _classCallCheck(this, CssUtils);
        }

        _createClass(CssUtils, [{
          key: "getMargins",
          value: function getMargins(margin) {
            return margin && typeof margin !== "object" ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject || (_templateObject = _taggedTemplateLiteral(["\n          margin: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin]) : margin && margin !== null ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject2 || (_templateObject2 = _taggedTemplateLiteral(["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["left"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["top"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["right"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["bottom"]]) : emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject3 || (_templateObject3 = _taggedTemplateLiteral(["\n          margin: 0px;\n        "])));
          }
        }, {
          key: "getTopMargin",
          value: function getTopMargin(margin) {
            return margin && typeof margin !== "object" ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject4 || (_templateObject4 = _taggedTemplateLiteral(["\n          margin-top: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin]) : margin && margin !== null ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject5 || (_templateObject5 = _taggedTemplateLiteral(["\n          margin-top: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["top"]]) : emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject6 || (_templateObject6 = _taggedTemplateLiteral(["\n          margin: 0px;\n        "])));
          }
        }, {
          key: "getPaddings",
          value: function getPaddings(padding) {
            return padding && typeof padding !== "object" ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject7 || (_templateObject7 = _taggedTemplateLiteral(["\n          padding: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding]) : padding && padding !== null ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject8 || (_templateObject8 = _taggedTemplateLiteral(["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "])), _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["left"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["top"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["right"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["bottom"]]) : emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject9 || (_templateObject9 = _taggedTemplateLiteral(["\n          padding: 0px;\n        "])));
          }
        }, {
          key: "calculateWidth",
          value: function calculateWidth(sizes, inputs) {
            var width = sizes[inputs.size];
            var margins = "";

            if (inputs.size === "fillParent" && inputs.margin) {
              margins = this.getPaddingOrMargin(sizes, inputs.margin);
            }

            var paddings = "";

            if (inputs.padding) {
              paddings = this.getPaddingOrMargin(sizes, inputs.padding);
            }

            if (paddings || margins) {
              return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject10 || (_templateObject10 = _taggedTemplateLiteral(["\n        width: calc(", " ", " ", ");\n      "])), width, paddings, margins);
            } else {
              return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject11 || (_templateObject11 = _taggedTemplateLiteral(["\n        width: ", ";\n      "])), width);
            }
          }
        }, {
          key: "getPaddingOrMargin",
          value: function getPaddingOrMargin(size, paddingOrMargin) {
            var finalPaddingOrMargin = "";

            if (paddingOrMargin && typeof paddingOrMargin !== "object") {
              finalPaddingOrMargin = " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin];
            } else if (size) {
              if (!paddingOrMargin["right"] && paddingOrMargin["left"]) {
                finalPaddingOrMargin = " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin["left"]];
              } else if (!paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin = " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin["right"]];
              } else if (paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin = " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin["left"]] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][paddingOrMargin["right"]];
              }
            }

            return finalPaddingOrMargin;
          }
        }, {
          key: "calculateWidthWithSize",
          value: function calculateWidthWithSize(size, padding) {
            var paddings = "";

            if (padding) {
              paddings = padding && typeof padding !== "object" ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding] : padding && size ? padding["right"] === undefined && padding["left"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["left"]] : padding["left"] === undefined && padding["right"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["right"]] : padding["left"] && padding["right"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["left"]] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["right"]] : "" : "";
            }

            return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject12 || (_templateObject12 = _taggedTemplateLiteral(["\n      width: calc(", " ", ");\n    "])), size, paddings);
          }
        }, {
          key: "calculateHeightWithSize",
          value: function calculateHeightWithSize(size, padding) {
            var paddings = "";

            if (padding) {
              paddings = padding && typeof padding !== "object" ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding] : padding && size ? padding["top"] === undefined && padding["bottom"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["bottom"]] : padding["bottom"] === undefined && padding["top"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["top"]] : padding["bottom"] && padding["top"] ? " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["bottom"]] + " - " + _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][padding["top"]] : "" : "";
            }

            return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject13 || (_templateObject13 = _taggedTemplateLiteral(["\n      height: calc(", " ", ");\n    "])), size, paddings);
          }
        }, {
          key: "calculateMinWidth",
          value: function calculateMinWidth(sizes, margin) {
            var value = margin && typeof margin !== "object" ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject14 || (_templateObject14 = _taggedTemplateLiteral(["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "])), sizes["small"], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin]) : margin ? margin["right"] === undefined && margin["left"] ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject15 || (_templateObject15 = _taggedTemplateLiteral(["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["left"]]) : margin["left"] === undefined && margin["right"] ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject16 || (_templateObject16 = _taggedTemplateLiteral(["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["right"]]) : margin["left"] && margin["right"] ? emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject17 || (_templateObject17 = _taggedTemplateLiteral(["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "])), sizes["small"], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["left"]], _variables__WEBPACK_IMPORTED_MODULE_2__["spaces"][margin["right"]]) : emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject18 || (_templateObject18 = _taggedTemplateLiteral(["\n              min-width: ", ";\n            "])), sizes["small"]) : emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject19 || (_templateObject19 = _taggedTemplateLiteral(["\n            min-width: ", ";\n          "])), sizes["small"]);
            return value;
          }
        }, {
          key: "getBoxShadow",
          value: function getBoxShadow(shadowDepth) {
            switch (shadowDepth) {
              case "1":
                return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject20 || (_templateObject20 = _taggedTemplateLiteral(["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "])));

              case "2":
                return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject21 || (_templateObject21 = _taggedTemplateLiteral(["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "])));

              default:
                return emotion__WEBPACK_IMPORTED_MODULE_1__["css"](_templateObject22 || (_templateObject22 = _taggedTemplateLiteral(["\n          box-shadow: none;\n        "])));
            }
          }
        }]);

        return CssUtils;
      }();

      CssUtils = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Injectable"])()], CssUtils);
      /***/
    },

    /***/
    0:
    /*!***************************!*\
      !*** multi ./src/main.ts ***!
      \***************************/

    /*! no static exports found */

    /***/
    function _(module, exports, __webpack_require__) {
      module.exports = __webpack_require__(
      /*! C:\Project\AssureClaimsDev\AssureClaimsDev\ngx-assureapp\halstack-angular-master\projects\dxc-ngx-cdk-examples\src\main.ts */
      "zUnb");
      /***/
    },

    /***/
    "0081":
    /*!************************************************!*\
      !*** ./src/app/pages/alert/alert.component.ts ***!
      \************************************************/

    /*! exports provided: AlertComponent */

    /***/
    function _(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AlertComponent", function () {
        return AlertComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_alert_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./alert.component.html */
      "b9AY");
      /* harmony import */


      var _alert_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./alert.component.scss */
      "Elg1");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var AlertComponent = /*#__PURE__*/function () {
        function AlertComponent() {
          _classCallCheck(this, AlertComponent);

          this.isVisible = false;
        }

        _createClass(AlertComponent, [{
          key: "handleVisibility",
          value: function handleVisibility() {
            this.isVisible = !this.isVisible;
          }
        }, {
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return AlertComponent;
      }();

      AlertComponent.ctorParameters = function () {
        return [];
      };

      AlertComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-alert',
        template: _raw_loader_alert_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_alert_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], AlertComponent);
      /***/
    },

    /***/
    "0xp1":
    /*!****************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!../dxc-ngx-cdk/src/lib/dxc-upload/dxc-upload.component.html ***!
      \****************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function xp1(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<dxc-transactions\n  *ngIf=\"uploadedVisibility()\"\n  [successfulCount]=\"getSuccessfullyUploadedFiles()\"\n  [filesSummary]=\"uploadedFiles\"\n></dxc-transactions>\n<dxc-drag-and-drop\n  *ngIf=\"toUploadVisibility()\"\n  [summaryVisible]=\"uploadedVisibility()\"\n  (onAddFile)=\"addFiles($event)\"\n  [tabIndexValue]=\"tabIndexValue\"\n></dxc-drag-and-drop>\n<dxc-files-to-upload\n  data-testid=\"filesToUpload\"\n  *ngIf=\"!toUploadVisibility()\"\n  [summaryVisible]=\"uploadedVisibility()\"\n  [filesToUpload]=\"getFilesToUpload()\"\n  (onAddFile)=\"addFiles($event)\"\n  (upload)=\"handleUpload()\"\n  [tabIndexValue]=\"tabIndexValue\"\n></dxc-files-to-upload>\n";
      /***/
    },

    /***/
    "10WL":
    /*!*********************************************************!*\
      !*** ./src/app/pages/slider/slider-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function WL(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = ".sliders-sections {\n  display: flex;\n}\n.sliders-sections > div {\n  margin: 10px;\n}\n.sliders-sections-dark {\n  background: black;\n}\n.sliders-sections-dark h4, .sliders-sections-dark h2 {\n  color: white;\n}\n.sliders-sections-dark > div {\n  display: flex;\n}\n.sliders-sections-dark > div div {\n  margin: 10px;\n  flex: none;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvc2xpZGVyL3NsaWRlci1pbmZvLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0ksYUFBQTtBQUNKO0FBQUk7RUFDSSxZQUFBO0FBRVI7QUFFQztFQUVJLGlCQUFBO0FBQUw7QUFDSztFQUNJLFlBQUE7QUFDVDtBQUNLO0VBRUksYUFBQTtBQUFUO0FBQ1M7RUFDRyxZQUFBO0VBQ0EsVUFBQTtBQUNaIiwiZmlsZSI6InByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvc2xpZGVyL3NsaWRlci1pbmZvLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiLnNsaWRlcnMtc2VjdGlvbnN7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICAmPmRpdiB7XG4gICAgICAgIG1hcmdpbjogMTBweDtcbiAgICB9XG4gICBcbiB9XG4gLnNsaWRlcnMtc2VjdGlvbnMtZGFyayB7XG4gICAgIFxuICAgICBiYWNrZ3JvdW5kOiBibGFjaztcbiAgICAgaDQsIGgyIHtcbiAgICAgICAgIGNvbG9yOndoaXRlO1xuICAgICB9XG4gICAgICY+ZGl2IHtcbiAgICAgICBcbiAgICAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICAgICBkaXYge1xuICAgICAgICAgICAgbWFyZ2luOiAxMHB4O1xuICAgICAgICAgICAgZmxleDogbm9uZTtcbiAgICAgICAgIH1cbiAgICAgIH1cbiB9Il19 */";
      /***/
    },

    /***/
    "3f5U":
    /*!*************************************************************!*\
      !*** ./src/app/pages/checkbox/checkbox-info.component.scss ***!
      \*************************************************************/

    /*! exports provided: default */

    /***/
    function f5U(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2NoZWNrYm94L2NoZWNrYm94LWluZm8uY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "4BLI":
    /*!********************************************************************!*\
      !*** ./src/app/pages/tabbed-section/tabbed-section.component.scss ***!
      \********************************************************************/

    /*! exports provided: default */

    /***/
    function BLI(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RhYmJlZC1zZWN0aW9uL3RhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "4Vzt":
    /*!********************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/heading/heading-info.component.html ***!
      \********************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function Vzt(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <div>\n    <h4>Headings</h4>\n    <div className=\"test-case\" id=\"heading-level1\">\n      <dxc-heading text=\"Hello world!\"></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-level2\">\n      <dxc-heading [level]=\"2\" text=\"Hello world!\"></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-level3\">\n      <dxc-heading [level]=\"3\" text=\"Hello world!\"></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-level4\">\n      <dxc-heading [level]=\"4\" text=\"Hello world!\"></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-level5\">\n      <dxc-heading [level]=\"5\" text=\"Hello world!\"></dxc-heading>\n    </div>\n  </div>\n  <div>\n    <h4>Weights headings</h4>\n    <div className=\"test-case\" id=\"weight-normal-heading-level1\">\n      <dxc-heading\n        text=\"Hello world!\"\n        weight=\"normal\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"weight-bold-heading-level1\">\n      <dxc-heading\n        text=\"Hello world!\"\n        weight=\"bold\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"weight-heading-level2\">\n      <dxc-heading\n        [level]=\"2\"\n        text=\"Hello world!\"\n        weight=\"light\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"weight-bold-heading-level2\">\n      <dxc-heading\n        [level]=\"2\"\n        text=\"Hello world!\"\n        weight=\"bold\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"weight-heading-level3\">\n        <dxc-heading\n          [level]=\"3\"\n          text=\"Hello world!\"\n          weight=\"light\"\n        ></dxc-heading>\n      </div>\n      <div className=\"test-case\" id=\"weight-bold-heading-level3\">\n        <dxc-heading\n          [level]=\"3\"\n          text=\"Hello world!\"\n          weight=\"bold\"\n        ></dxc-heading>\n      </div>\n      <div className=\"test-case\" id=\"weight-heading-level4\">\n        <dxc-heading\n          [level]=\"4\"\n          text=\"Hello world!\"\n          weight=\"light\"\n        ></dxc-heading>\n      </div>\n      <div className=\"test-case\" id=\"weight-bold-heading-level4\">\n        <dxc-heading\n          [level]=\"4\"\n          text=\"Hello world!\"\n          weight=\"bold\"\n        ></dxc-heading>\n      </div>\n      <div className=\"test-case\" id=\"weight-heading-level5\">\n        <dxc-heading\n          [level]=\"5\"\n          text=\"Hello world!\"\n          weight=\"light\"\n        ></dxc-heading>\n      </div>\n      <div className=\"test-case\" id=\"weight-bold-heading-level5\">\n        <dxc-heading\n          [level]=\"5\"\n          text=\"Hello world!\"\n          weight=\"bold\"\n        ></dxc-heading>\n      </div>\n  </div>\n  <div>\n    <h4>Headings with margin</h4>\n    <div className=\"test-case\" id=\"heading-margin-xxsmall\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"xxsmall\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-xsmall\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"xsmall\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-small\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"small\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-medium\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"medium\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-large\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"large\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-xlarge\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"xlarge\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n    <div className=\"test-case\" id=\"heading-margin-xxlarge\">\n      <dxc-heading\n        [level]=\"5\"\n        margin=\"xxlarge\"\n        text=\"Hello world!\"\n      ></dxc-heading>\n    </div>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "5cYm":
    /*!*****************************************************!*\
      !*** ./src/app/pages/table/table-info.component.ts ***!
      \*****************************************************/

    /*! exports provided: TableInfoComponent */

    /***/
    function cYm(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TableInfoComponent", function () {
        return TableInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_table_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./table-info.component.html */
      "y3+U");
      /* harmony import */


      var _table_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./table-info.component.scss */
      "jWbV");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var TableInfoComponent = function TableInfoComponent() {
        _classCallCheck(this, TableInfoComponent);
      };

      TableInfoComponent.ctorParameters = function () {
        return [];
      };

      TableInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'table-info',
        template: _raw_loader_table_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_table_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TableInfoComponent);
      /***/
    },

    /***/
    "5g7W":
    /*!*******************************************!*\
      !*** ../dxc-ngx-cdk/src/lib/variables.ts ***!
      \*******************************************/

    /*! exports provided: colors, spaces, responsiveSizes */

    /***/
    function g7W(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "colors", function () {
        return colors;
      });
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "spaces", function () {
        return spaces;
      });
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "responsiveSizes", function () {
        return responsiveSizes;
      });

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
      var spaces = {
        xxsmall: "6px",
        xsmall: "16px",
        small: "24px",
        medium: "36px",
        large: "48px",
        xlarge: "64px",
        xxlarge: "100px"
      };
      var responsiveSizes = {
        mobileSmall: "320",
        mobileMedium: "375",
        mobileLarge: "425",
        tablet: "768",
        laptop: "1024",
        desktop: "1440"
      };
      /***/
    },

    /***/
    "6GPg":
    /*!*******************************************************!*\
      !*** ./src/app/pages/select/select-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: SelectInfoComponent */

    /***/
    function GPg(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "SelectInfoComponent", function () {
        return SelectInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_select_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./select-info.component.html */
      "KTRf");
      /* harmony import */


      var _select_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./select-info.component.scss */
      "u4Ca");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var SelectInfoComponent = /*#__PURE__*/function () {
        function SelectInfoComponent() {
          _classCallCheck(this, SelectInfoComponent);

          this.optionsWithoutIcon = [{
            value: 1,
            label: "Amazon"
          }, {
            value: 2,
            label: "Ebay"
          }, {
            value: 3,
            label: "Apple"
          }, {
            value: 4,
            label: "Google"
          }];
          this.optionsWithIcon = [{
            value: 1,
            iconSrc: "assets/images/home.svg"
          }, {
            value: 2,
            iconSrc: "assets/images/home.svg"
          }, {
            value: 3,
            iconSrc: "assets/images/home.svg"
          }];
          this.optionsWithIconAndLabels = [{
            value: 1,
            iconSrc: "assets/images/home.svg",
            label: "Home"
          }, {
            value: 2,
            iconSrc: "assets/images/home.svg",
            label: "House"
          }, {
            value: 3,
            iconSrc: "assets/images/home.svg",
            label: "Home is the selected option for this select component of the Csss"
          }];
          this.optionsWithIconAndLabelsMinLongOneLine = [{
            value: 1,
            iconSrc: "assets/images/home.svg",
            label: "Ho"
          }, {
            value: 2,
            iconSrc: "assets/images/home.svg",
            label: "Housesssssssssssssssssss"
          }, {
            value: 3,
            iconSrc: "assets/images/home.svg",
            label: "Home is the selected option for this select component12"
          }, {
            value: 4,
            iconSrc: "assets/images/home.svg",
            label: "Housessssssssssssssssss"
          }, {
            value: 5,
            iconSrc: "assets/images/home.svg",
            label: "Home is the selected opt"
          }];
          this.optionsWithIconAndLabelsMaxLongMultiLine = [{
            value: 1,
            iconSrc: "assets/images/home.svg",
            label: "Hom"
          }, {
            value: 2,
            iconSrc: "assets/images/home.svg",
            label: "Housesssssssssssssssssss"
          }, {
            value: 3,
            iconSrc: "assets/images/home.svg",
            label: "Home is the selected option for this select component123"
          }];
          this.longOptionLabels = [{
            value: 1,
            label: "Home is the selected option for this select component of the Css"
          }, {
            value: 2,
            label: "Houses"
          }, {
            value: 3,
            label: "Housess"
          }, {
            value: 4,
            label: "Habitatsssssssssssssssssssss"
          }, {
            value: 5,
            label: "Habitatssssssssssssssssssssss"
          }, {
            value: 6,
            label: "Home is the selected option for this select component of the Csss"
          }, {
            value: 7,
            label: "Home is the selected option for this select component of this"
          }];
          this.inputValue = "1";
          this.multipleSelected = '';
          this.multipleValue = [];
          this.value = "option41";
        }

        _createClass(SelectInfoComponent, [{
          key: "onChange",
          value: function onChange($event) {
            // this.inputValue = $event;
            console.log('event emitted: ' + $event);
            this.value = $event;
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(value) {
            console.debug("uncontrolled change: " + value);
          }
        }, {
          key: "onMultipleChange",
          value: function onMultipleChange($event) {
            this.multipleValue = $event;
            console.log('new multiple value: ' + this.multipleValue);
          }
        }, {
          key: "onMultipleUncontrolledChange",
          value: function onMultipleUncontrolledChange(value) {
            console.debug("multiple uncontrolled change: " + value);
          }
        }]);

        return SelectInfoComponent;
      }();

      SelectInfoComponent.ctorParameters = function () {
        return [];
      };

      SelectInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'select-info',
        template: _raw_loader_select_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_select_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], SelectInfoComponent);
      /***/
    },

    /***/
    "6JcF":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/switch/switch-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function JcF(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<h4>Uncontrolled Component</h4>\n  <div className=\"test-case\" id=\"uncontrolled\">\n    <dxc-switch\n    labelPosition=\"before\"\n    label=\"Switch\"\n    (onChange)=\"onUncontrolledChange($event)\"\n  ></dxc-switch>\n  </div>\n<div className=\"test-case\" id=\"label-before\">\n  <h4>Label before</h4>\n  <dxc-switch\n    [checked]=\"checked\"\n    labelPosition=\"before\"\n    label=\"Switch\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"label-after\">\n  <h4>Label after</h4>\n  <dxc-switch\n    [checked]=\"checked\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"light-theme\">\n  <h4>Light theme</h4>\n  <dxc-switch\n    [checked]=\"checked\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"color-checked\">\n  <h4>Color checked switch</h4>\n  <dxc-switch\n    checked=\"true\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"color-unchecked\">\n  <h4>Color unchecked switch</h4>\n  <dxc-switch\n    [checked]=\"checked\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"disabled-switch\">\n  <h4>Disabled switch</h4>\n  <dxc-switch\n    disabled=\"true\"\n    [checked]=\"checked\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div className=\"test-case\" id=\"required-switch\">\n  <h4>Required switch</h4>\n  <dxc-switch\n    required=\"true\"\n    [checked]=\"checked\"\n    labelPosition=\"after\"\n    label=\"Switch\"\n    (onChange)=\"onChange()\"\n  ></dxc-switch>\n</div>\n\n<div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"small-size-single-line\">\n    <h5>Small size - Label max size single line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch \"\n      (onChange)=\"onChange()\"\n      size=\"small\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"small-size-multi-line\">\n    <h5>Small size - Label min size multi line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch s\"\n      (onChange)=\"onChange()\"\n      size=\"small\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"medium-size-single-line\">\n    <h5>Medium size - Label max size single line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch size example la\"\n      (onChange)=\"onChange()\"\n      size=\"medium\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"medium-size-multi-line\">\n    <h5>Medium size - Label min size multi line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch size example lab\"\n      (onChange)=\"onChange()\"\n      size=\"medium\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"large-size-single-line\">\n    <h5>Large size - Label max size single line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch size example label switch switch switch switch s\"\n      (onChange)=\"onChange()\"\n      size=\"large\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"large-size-multi-line\">\n    <h5>Large size - Label min size multi line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch size example label switch switch switch switch sw\"\n      (onChange)=\"onChange()\"\n      size=\"large\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"fillParent-size-single-line\">\n    <h5>FillParent size - Label max size single line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"FillParent size example label switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch s\"\n      (onChange)=\"onChange()\"\n      size=\"fillParent\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"fillParent-size-multi-line\">\n    <h5>FillParent size - Label min size multi line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"FillParent size example label switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch sw\"\n      (onChange)=\"onChange()\"\n      size=\"fillParent\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"fitContent-size-single-line\">\n    <h5>FitContent size - Label max size single line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"FitContent size example label switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch\"\n      (onChange)=\"onChange()\"\n      size=\"fitContent\"\n    ></dxc-switch>\n  </div>\n\n  <div className=\"test-case\" id=\"fitContent-size-multi-line\">\n    <h5>FitContent size - Label min size multi line</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"FitContent size example label switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch switch s\"\n      (onChange)=\"onChange()\"\n      size=\"fitContent\"\n    ></dxc-switch>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"xxsmall\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"xxsmall\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"small\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"medium\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"large\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"xlarge\"\n    ></dxc-switch>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-switch\n      [checked]=\"checked\"\n      labelPosition=\"after\"\n      label=\"Switch\"\n      (onChange)=\"onChange()\"\n      margin=\"xlarge\"\n    ></dxc-switch>\n  </div>\n</div>";
      /***/
    },

    /***/
    "6Xxa":
    /*!**********************************************************!*\
      !*** ./src/app/pages/accordion/accordion.component.scss ***!
      \**********************************************************/

    /*! exports provided: default */

    /***/
    function Xxa(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2FjY29yZGlvbi9hY2NvcmRpb24uY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "8LE0":
    /*!****************************************************!*\
      !*** ./src/app/pages/spinner/spinner.component.ts ***!
      \****************************************************/

    /*! exports provided: SpinnerInfoComponent */

    /***/
    function LE0(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "SpinnerInfoComponent", function () {
        return SpinnerInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_spinner_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./spinner.component.html */
      "JFiL");
      /* harmony import */


      var _spinner_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./spinner.component.scss */
      "QzQ5");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var SpinnerInfoComponent = /*#__PURE__*/function () {
        function SpinnerInfoComponent() {
          _classCallCheck(this, SpinnerInfoComponent);

          this.checked = false;
        }

        _createClass(SpinnerInfoComponent, [{
          key: "onChange",
          value: function onChange() {}
        }]);

        return SpinnerInfoComponent;
      }();

      SpinnerInfoComponent.ctorParameters = function () {
        return [];
      };

      SpinnerInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'spinner-info',
        template: _raw_loader_spinner_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_spinner_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], SpinnerInfoComponent);
      /***/
    },

    /***/
    "8gm/":
    /*!************************************************!*\
      !*** ./src/app/pages/chip/chip.component.scss ***!
      \************************************************/

    /*! exports provided: default */

    /***/
    function gm(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2NoaXAvY2hpcC5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "9LxU":
    /*!*******************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/box/box.component.html ***!
      \*******************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function LxU(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n\n      <div>\n        <h4>Sizes</h4>\n        <div className=\"test-case\" id=\"small-size\">\n          <dxc-box size=\"small\" margin=\"small\">\n            Small Box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"medium-size\">\n          <dxc-box size=\"medium\" margin=\"small\">\n            Medium Box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"large-size\">\n          <dxc-box size=\"large\" margin=\"small\">\n            Large Box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"fillParent-size\">\n          <dxc-box size=\"fillParent\" margin=\"small\">\n            fillParent Box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"fitcontent-size\">\n          <dxc-box size=\"fitcontent\" margin=\"small\">\n            fitcontent Box\n          </dxc-box>\n        </div>\n        <h4>Margins</h4>\n        <div className=\"test-case\" id=\"margin-xxsmall\">\n          <dxc-box size=\"medium\" display=\"flex\" margin=\"xxsmall\">\n            xxSmall margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-xsmall\">\n          <dxc-box size=\"medium\" margin=\"xsmall\">\n            xSmall margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-small\">\n          <dxc-box size=\"medium\" margin=\"small\">\n            Small margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-medium\">\n          <dxc-box size=\"medium\" margin=\"medium\">\n            Medium margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-large\">\n          <dxc-box size=\"medium\" margin=\"large\">\n            Large margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-xlarge\">\n          <dxc-box size=\"medium\" margin=\"xlarge\">\n            xLarge margin box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"margin-xxlarge\">\n          <dxc-box size=\"medium\" margin=\"xxlarge\">\n            xxLarge margin box\n          </dxc-box>\n        </div>\n        <h4>Paddings</h4>\n        <div className=\"test-case\" id=\"padding-xxsmall\">\n          <dxc-box size=\"medium\" padding=\"xxsmall\">\n            xxSmall padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-xsmall\">\n          <dxc-box size=\"medium\" padding=\"xsmall\">\n            xSmall padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-small\">\n          <dxc-box size=\"medium\" padding=\"small\">\n            Small padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-medium\">\n          <dxc-box size=\"medium\" padding=\"medium\">\n            Medium padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-large\">\n          <dxc-box size=\"medium\" padding=\"large\">\n            Large padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-xlarge\">\n          <dxc-box size=\"medium\" padding=\"xlarge\">\n            xLarge padding box\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"padding-xxlarge\">\n          <dxc-box size=\"medium\" padding=\"xxlarge\">\n            xxLarge padding box\n          </dxc-box>\n        </div>\n        <h4>Shadow Depth</h4>\n        <div className=\"test-case\" id=\"shadowDepth-0\">\n          <dxc-box size=\"medium\" margin=\"medium\" shadowDepth=0>\n            Shadow Depth 0\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"shadowDepth-1\">\n          <dxc-box size=\"medium\" margin=\"medium\" shadowDepth=1>\n            Shadow Depth 1\n          </dxc-box>\n        </div>\n        <div className=\"test-case\" id=\"shadowDepth-2\">\n          <dxc-box size=\"medium\" margin=\"medium\" shadowDepth=2>\n            Shadow Depth 2\n          </dxc-box>\n        </div>\n        <h4>Examples</h4>\n        <dxc-box\n          margin=\"medium\"\n          padding=\"medium\"\n          shadowDepth=1\n          display=\"block\"\n          size=\"medium\"\n        >\n          Hola que tal\n        </dxc-box>\n        <dxc-box\n          margin=\"medium\"\n          padding=\"medium\"\n          shadowDepth=1\n          display=\"block\"\n          size=\"large\"\n        >\n          Hola que tal\n        </dxc-box>\n        <dxc-box\n          margin=\"medium\"\n          padding=\"medium\"\n          shadowDepth=1\n          display=\"block\"\n          size=\"small\"\n        >\n          Hola que tal\n        </dxc-box>\n        <div style= \"width: 250px\">\n          <dxc-box\n            margin=\"medium\"\n            padding=\"medium\"\n            shadowDepth=1\n            display=\"block\"\n            size=\"fillParent\"\n          >\n            Hola que tal\n          </dxc-box>\n        </div>\n      </div>\n</div>\n\n";
      /***/
    },

    /***/
    "9XYi":
    /*!********************************************************************!*\
      !*** ./src/app/pages/accordion-group/accordion-group.component.ts ***!
      \********************************************************************/

    /*! exports provided: AccordionGroupComponent */

    /***/
    function XYi(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AccordionGroupComponent", function () {
        return AccordionGroupComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_accordion_group_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./accordion-group.component.html */
      "imP4");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var AccordionGroupComponent = /*#__PURE__*/function () {
        function AccordionGroupComponent() {
          _classCallCheck(this, AccordionGroupComponent);

          this.homeLogo = './assets/images/home.svg';
          this.facebookLogo = './assets/images/facebook.svg';
          this.isExpanded = 1;
        }

        _createClass(AccordionGroupComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "changeIsExpanded",
          value: function changeIsExpanded($event) {
            console.log("changeIsExpanded:", $event);
          }
        }, {
          key: "uncontrolledIsExpanded",
          value: function uncontrolledIsExpanded($event) {
            console.log('uncontrolled: ' + $event);
          }
        }, {
          key: "onCloseControlled",
          value: function onCloseControlled($value) {
            console.log("onCloseControlled:", $value);
            this.isExpanded = this.isExpanded === $value ? null : $value;
          }
        }]);

        return AccordionGroupComponent;
      }();

      AccordionGroupComponent.ctorParameters = function () {
        return [];
      };

      AccordionGroupComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_2__["Component"])({
        selector: 'accordion-group',
        template: _raw_loader_accordion_group_component_html__WEBPACK_IMPORTED_MODULE_1__["default"]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], AccordionGroupComponent);
      /***/
    },

    /***/
    "9cCC":
    /*!******************************************************************!*\
      !*** ./src/app/pages/tabbed-section/tabbed-section.component.ts ***!
      \******************************************************************/

    /*! exports provided: TabbedSectionComponent */

    /***/
    function cCC(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TabbedSectionComponent", function () {
        return TabbedSectionComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_tabbed_section_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./tabbed-section.component.html */
      "d3/m");
      /* harmony import */


      var _tabbed_section_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./tabbed-section.component.scss */
      "4BLI");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var TabbedSectionComponent = /*#__PURE__*/function () {
        function TabbedSectionComponent() {
          _classCallCheck(this, TabbedSectionComponent);

          this.sections = new Array();
        }

        _createClass(TabbedSectionComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {
            this.sections.push({
              id: 0,
              label: 'TAB 1',
              selector: 'tab1-selector'
            }, {
              id: 1,
              label: 'TAB 2',
              selector: 'tab2-selector'
            }, {
              id: 2,
              label: 'TAB 3',
              selector: 'tab3-selector'
            });
          }
        }]);

        return TabbedSectionComponent;
      }();

      TabbedSectionComponent.ctorParameters = function () {
        return [];
      };

      TabbedSectionComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-tabbed-section',
        template: _raw_loader_tabbed_section_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_tabbed_section_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TabbedSectionComponent);
      /***/
    },

    /***/
    "AGRn":
    /*!********************************************!*\
      !*** ./src/app/pages/all/all.component.ts ***!
      \********************************************/

    /*! exports provided: AllComponent */

    /***/
    function AGRn(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AllComponent", function () {
        return AllComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_all_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./all.component.html */
      "qBL6");
      /* harmony import */


      var _all_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./all.component.scss */
      "Cd84");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var AllComponent = /*#__PURE__*/function () {
        function AllComponent() {
          _classCallCheck(this, AllComponent);
        }

        _createClass(AllComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return AllComponent;
      }();

      AllComponent.ctorParameters = function () {
        return [];
      };

      AllComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-all',
        template: _raw_loader_all_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_all_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], AllComponent);
      /***/
    },

    /***/
    "AoQK":
    /*!***********************************************************!*\
      !*** ./src/app/pages/dropdown/dropdown-info.component.ts ***!
      \***********************************************************/

    /*! exports provided: DropdownInfoComponent */

    /***/
    function AoQK(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "DropdownInfoComponent", function () {
        return DropdownInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_dropdown_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./dropdown-info.component.html */
      "uhiN");
      /* harmony import */


      var _dropdown_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./dropdown-info.component.scss */
      "F8CG");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var DropdownInfoComponent = /*#__PURE__*/function () {
        function DropdownInfoComponent() {
          _classCallCheck(this, DropdownInfoComponent);

          this.optionsWithoutIcon = [{
            value: 1,
            label: "Facebook"
          }, {
            value: 2,
            label: "Twitter"
          }, {
            value: 3,
            label: "Linkedin"
          }];
        }

        _createClass(DropdownInfoComponent, [{
          key: "selected",
          value: function selected($event) {
            console.log($event);
          }
        }]);

        return DropdownInfoComponent;
      }();

      DropdownInfoComponent.ctorParameters = function () {
        return [];
      };

      DropdownInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'dropdown-info',
        template: _raw_loader_dropdown_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_dropdown_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], DropdownInfoComponent);
      /***/
    },

    /***/
    "AytR":
    /*!*****************************************!*\
      !*** ./src/environments/environment.ts ***!
      \*****************************************/

    /*! exports provided: environment */

    /***/
    function AytR(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "environment", function () {
        return environment;
      }); // This file can be replaced during build by using the `fileReplacements` array.
      // `ng build --prod` replaces `environment.ts` with `environment.prod.ts`.
      // The list of file replacements can be found in `angular.json`.


      var environment = {
        production: false
      };
      /*
       * For easier debugging in development mode, you can import the following file
       * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
       *
       * This import should be commented out in production mode because it will have a negative impact
       * on performance if an error is thrown.
       */
      // import 'zone.js/dist/zone-error';  // Included with Angular CLI.

      /***/
    },

    /***/
    "BiVq":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/header/header-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function BiVq(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"light-theme\">\n  <h4>Light theme and default icon</h4>\n  <dxc-header></dxc-header>\n</div>\n\n<div className=\"test-case\" id=\"custom-header\">\n  <h4>Header with custom content</h4>\n  <dxc-header logoSrc=\"./assets/images/invision.png\">\n    <div id=\"unresponsive\">\n      <dxc-dropdown label=\"Dropdown\" size=\"medium\">\n        <dxc-dropdown-option label=\"testing label 1\" value=\"1\">\n        </dxc-dropdown-option>\n        <dxc-dropdown-option\n          label=\"testing label 2\"\n          value=\"2\"\n        ></dxc-dropdown-option>\n        <dxc-dropdown-option\n          label=\"testing label 3\"\n          value=\"3\"\n        ></dxc-dropdown-option>\n      </dxc-dropdown>\n    </div>\n    <div id=\"responsive\">\n      <dxc-button label=\"Button\" margin=\"xsmall\"> </dxc-button>\n    </div>\n  </dxc-header>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-header margin=\"xxsmall\" logoSrc=\"./assets/images/yahoo.png\">\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-header margin=\"xsmall\"> </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-header margin=\"small\"> </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-header margin=\"medium\"> </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-header margin=\"large\"> </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-header margin=\"xlarge\"> </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-header margin=\"xxlarge\"> </dxc-header>\n  </div>\n</div>\n\n<div>\n  <h4>Paddings</h4>\n  <div className=\"test-case\" id=\"xxsmall-padding\">\n    <h5>xxsmall padding</h5>\n    <dxc-header [padding]=\"paddingXxSmall\" logoSrc=\"./assets/images/yahoo.png\">\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-padding\">\n    <h5>xsmall padding</h5>\n    <dxc-header\n      [padding]=\"paddingXSmall\"\n      logoSrc=\"./assets/images/invision.png\"\n    >\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"small-padding\">\n    <h5>Small padding</h5>\n    <dxc-header\n      [padding]=\"paddingSmall\"\n      logoSrc=\"./assets/images/skyscanner.jpeg\"\n    >\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"medium-padding\">\n    <h5>Medium padding</h5>\n    <dxc-header [padding]=\"paddingMedium\">\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"large-padding\">\n    <h5>Large padding</h5>\n    <dxc-header [padding]=\"paddingLarge\">\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-padding\">\n    <h5>xlarge padding</h5>\n    <dxc-header [padding]=\"paddingXLarge\">\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-padding\">\n    <h5>xxlarge padding</h5>\n    <dxc-header [padding]=\"paddingXxLarge\" logoSrc=\"./assets/images/yahoo.png\">\n      <div id=\"unresponsive\">\n        <dxc-button label=\"Custom Button\" (onClick)=\"(onClick)\"></dxc-button>\n      </div>\n    </dxc-header>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "Boqy":
    /*!*****************************************************!*\
      !*** ./src/app/pages/card/card-info.component.scss ***!
      \*****************************************************/

    /*! exports provided: default */

    /***/
    function Boqy(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2NhcmQvY2FyZC1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "Cd84":
    /*!**********************************************!*\
      !*** ./src/app/pages/all/all.component.scss ***!
      \**********************************************/

    /*! exports provided: default */

    /***/
    function Cd84(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2FsbC9hbGwuY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "DAvf":
    /*!*********************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/chip/chip.component.html ***!
      \*********************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function DAvf(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <dxc-chip\n    label=\"Chip with prefix\"\n    margin=\"small\"\n    (prefixIconClick)=\"onClick()\"\n  >\n    <dxc-chip-prefix-icon>\n\n      <svg\n        version=\"1.1\"\n        xmlns=\"http://www.w3.org/2000/svg\"\n        xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n        x=\"0px\"\n        y=\"0px\"\n        width=\"24px\"\n        height=\"24px\"\n        viewBox=\"0 0 24 24\"\n        enable-background=\"new 0 0 24 24\"\n        xml:space=\"preserve\"\n      >\n        <g id=\"Bounding_Box\">\n          <rect fill=\"none\" width=\"24\" height=\"24\" />\n        </g>\n        <g id=\"Master\">\n          <path\n            d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n          />\n        </g>\n      </svg>\n    </dxc-chip-prefix-icon>\n  </dxc-chip>\n\n  <dxc-chip\n  label=\"Chip with prefix\"\n  margin=\"small\"\n  (prefixIconClick)=\"onClick()\"\n  [disabled]=\"true\"\n>\n  <dxc-chip-prefix-icon>\n\n    <svg\n      version=\"1.1\"\n      xmlns=\"http://www.w3.org/2000/svg\"\n      xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n      x=\"0px\"\n      y=\"0px\"\n      width=\"24px\"\n      height=\"24px\"\n      viewBox=\"0 0 24 24\"\n      enable-background=\"new 0 0 24 24\"\n      xml:space=\"preserve\"\n    >\n      <g id=\"Bounding_Box\">\n        <rect fill=\"none\" width=\"24\" height=\"24\" />\n      </g>\n      <g id=\"Master\">\n        <path\n          d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n        />\n      </g>\n    </svg>\n  </dxc-chip-prefix-icon>\n</dxc-chip>\n</div>\n";
      /***/
    },

    /***/
    "Elg1":
    /*!**************************************************!*\
      !*** ./src/app/pages/alert/alert.component.scss ***!
      \**************************************************/

    /*! exports provided: default */

    /***/
    function Elg1(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2FsZXJ0L2FsZXJ0LmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "F8CG":
    /*!*************************************************************!*\
      !*** ./src/app/pages/dropdown/dropdown-info.component.scss ***!
      \*************************************************************/

    /*! exports provided: default */

    /***/
    function F8CG(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "div.dark {\n  background: black;\n}\n\n.dark h2 {\n  color: white;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvZHJvcGRvd24vZHJvcGRvd24taW5mby5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNFLGlCQUFBO0FBQ0Y7O0FBR0U7RUFDRSxZQUFBO0FBQUoiLCJmaWxlIjoicHJvamVjdHMvZHhjLW5neC1jZGstZXhhbXBsZXMvc3JjL2FwcC9wYWdlcy9kcm9wZG93bi9kcm9wZG93bi1pbmZvLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiZGl2LmRhcmsge1xuICBiYWNrZ3JvdW5kOiBibGFjaztcbn1cblxuLmRhcmsge1xuICBoMiB7XG4gICAgY29sb3I6d2hpdGU7XG4gIH1cbn0iXX0= */";
      /***/
    },

    /***/
    "FSiv":
    /*!*******************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/resultset-table/resultset-table.component.html ***!
      \*******************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function FSiv(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<h4>Margins</h4>\n<h5>xxsmall margin</h5>\n<div className=\"test-case\" id=\"xxsmall\">\n  <dxc-resultset-table\n    [itemsPerPage]=\"itemsPerPage\"\n    [itemsPerPageOptions]=\"options\"\n    (itemsPerPageFunction)=\"itemsPerPageEvent($event)\"\n    [collectionResource]=\"data\"\n    goToPage=\"true\"\n  >\n    <ng-container dxcColumnDef=\"user\">\n      <td *dxcCellDef=\"let item\">\n        {{ item['user'] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>xsmall margin</h5>\n<div className=\"test-case\" id=\"xsmall\">\n  <dxc-resultset-table\n    itemsPerPage=\"1\"\n    [collectionResource]=\"data\"\n    margin=\"xsmall\"\n    [showGoToPage]=\"falseShowGoToPage\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>small margin</h5>\n<div className=\"test-case\" id=\"small\">\n  <dxc-resultset-table\n    itemsPerPage=\"2\"\n    [collectionResource]=\"data\"\n    margin=\"small\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>medium margin</h5>\n<div className=\"test-case\" id=\"medium\">\n  <dxc-resultset-table\n    itemsPerPage=\"2\"\n    [collectionResource]=\"data\"\n    margin=\"medium\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>large margin</h5>\n<div className=\"test-case\" id=\"large\">\n  <dxc-resultset-table\n    itemsPerPage=\"3\"\n    [collectionResource]=\"data\"\n    margin=\"large\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>xlarge margin</h5>\n<div className=\"test-case\" id=\"xlarge\">\n  <dxc-resultset-table\n    itemsPerPage=\"4\"\n    [collectionResource]=\"data\"\n    margin=\"xlarge\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n\n<h5>xxlarge margin</h5>\n<div className=\"test-case\" id=\"xxlarge\">\n  <dxc-resultset-table\n    itemsPerPage=\"4\"\n    [collectionResource]=\"data\"\n    margin=\"xxlarge\"\n  >\n    <ng-container\n      dxcColumnDef=\"user\"\n      [sortable]=\"{ isSortable: true, propertyName: 'user' }\"\n    >\n      <td *dxcCellDef=\"let item\">\n        {{ item[\"user\"] }}\n      </td>\n    </ng-container>\n    <ng-container dxcColumnDef=\"email\">\n      <td *dxcCellDef=\"let item\">\n        <dxc-button [label]=\"item['email']\"></dxc-button>\n      </td>\n    </ng-container>\n  </dxc-resultset-table>\n</div>\n";
      /***/
    },

    /***/
    "GMrD":
    /*!********************************************************!*\
      !*** ./src/app/pages/accordion/accordion.component.ts ***!
      \********************************************************/

    /*! exports provided: AccordionComponent */

    /***/
    function GMrD(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AccordionComponent", function () {
        return AccordionComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_accordion_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./accordion.component.html */
      "ShxF");
      /* harmony import */


      var _accordion_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./accordion.component.scss */
      "6Xxa");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var AccordionComponent = /*#__PURE__*/function () {
        function AccordionComponent() {
          _classCallCheck(this, AccordionComponent);

          this.isExpanded = false;
          this.homeLogo = './assets/images/home.svg';
          this.facebookLogo = './assets/images/facebook.svg';
        }

        _createClass(AccordionComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "changeIsExpanded",
          value: function changeIsExpanded($event) {
            this.isExpanded = $event;
            console.log($event);
          }
        }, {
          key: "uncontrolledIsExpanded",
          value: function uncontrolledIsExpanded($event) {
            console.log('uncontrolled: ' + $event);
          }
        }]);

        return AccordionComponent;
      }();

      AccordionComponent.ctorParameters = function () {
        return [];
      };

      AccordionComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-accordion',
        template: _raw_loader_accordion_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_accordion_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], AccordionComponent);
      /***/
    },

    /***/
    "GQjD":
    /*!**************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/tabs/tabs-info.component.html ***!
      \**************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function GQjD(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <h3>Uncontrolled tabs</h3>\n  <dxc-tabs iconPosition=\"top\">\n    <dxc-tab label=\"Tab 1\" (onTabClick)=\"uncontrolledTabClicked($event)\" (onTabHover)=\"hover()\">\n      <dxc-tab-icon>\n        <svg\n          version=\"1.1\"\n          xmlns=\"http://www.w3.org/2000/svg\"\n          xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n          x=\"0px\"\n          y=\"0px\"\n          width=\"24px\"\n          height=\"24px\"\n          viewBox=\"0 0 24 24\"\n          enable-background=\"new 0 0 24 24\"\n          xml:space=\"preserve\"\n        >\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-tab-icon>\n    </dxc-tab>\n    <dxc-tab\n      label=\"Tab 2\"\n      (onTabClick)=\"uncontrolledTabClicked($event)\"\n      (onTabHover)=\"hover()\"\n    ></dxc-tab>\n    <dxc-tab\n      label=\"Tab 3\"\n      (onTabClick)=\"uncontrolledTabClicked()\"\n      (onTabHover)=\"hover()\"\n    ></dxc-tab>\n  </dxc-tabs>\n</div>\n<div>\n  <h3>Tabs with left icon</h3>\n  <dxc-tabs iconPosition=\"left\">\n    <dxc-tab label=\"Tab 1\">\n      <dxc-tab-icon>\n        <svg\n          version=\"1.1\"\n          xmlns=\"http://www.w3.org/2000/svg\"\n          xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n          x=\"0px\"\n          y=\"0px\"\n          width=\"24px\"\n          height=\"24px\"\n          viewBox=\"0 0 24 24\"\n          enable-background=\"new 0 0 24 24\"\n          xml:space=\"preserve\"\n        >\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-tab-icon>\n    </dxc-tab>\n    <dxc-tab label=\"Tab 2\"></dxc-tab>\n    <dxc-tab label=\"Tab 3\"></dxc-tab>\n  </dxc-tabs>\n</div>\n<div style=\"width: 500px\">\n  <h3>Tab index</h3>\n  <dxc-tabs margin=\"small\" [activeTabIndex]=\"tabId\">\n    <dxc-tab label=\"Tab 1\" (onTabClick)=\"tabClicked($event)\"></dxc-tab>\n    <dxc-tab label=\"Tab 2\" (onTabClick)=\"tabClicked($event)\"></dxc-tab>\n    <dxc-tab label=\"Tab 3\" (onTabClick)=\"tabClicked($event)\"></dxc-tab>\n  </dxc-tabs>\n</div>\n<div>\n  <h3>Tabs with static index</h3>\n  <dxc-tabs [activeTabIndex]=\"1\">\n    <dxc-tab label=\"Tab 1\"></dxc-tab>\n    <dxc-tab label=\"Tab 2\"></dxc-tab>\n    <dxc-tab label=\"Tab 3\" [disabled]=\"true\"></dxc-tab>\n  </dxc-tabs>\n</div>\n<div>\n  <h3>Tabs with content</h3>\n  <dxc-tabs>\n    <dxc-tab label=\"Tab 1\"\n      ><div style=\"background: #444c99; height: 200px; margin: 15px\">\n        Content1\n      </div></dxc-tab\n    >\n    <dxc-tab label=\"Tab 2\"\n      ><div style=\"background: #04f397; height: 200px; margin: 15px\">\n        Content1\n      </div></dxc-tab\n    >\n    <dxc-tab label=\"Tab 3\"\n      ><div style=\"background: #f3db04; height: 200px; margin: 15px\">\n        Content1\n      </div></dxc-tab\n    >\n  </dxc-tabs>\n</div>\n<div>\n  <h3>Margins</h3>\n  <div>\n    <h3>xxsmall</h3>\n    <dxc-tabs margin=\"xxsmall\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>xsmall</h3>\n    <dxc-tabs margin=\"xsmall\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>small</h3>\n    <dxc-tabs margin=\"small\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>medium</h3>\n    <dxc-tabs margin=\"medium\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>large</h3>\n    <dxc-tabs margin=\"large\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>xlarge</h3>\n    <dxc-tabs margin=\"xlarge\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n    <h3>xxlarge</h3>\n    <dxc-tabs margin=\"xxlarge\">\n      <dxc-tab label=\"Tab 1\"></dxc-tab>\n      <dxc-tab label=\"Tab 2\"></dxc-tab>\n      <dxc-tab label=\"Tab 3\"></dxc-tab>\n    </dxc-tabs>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "Hq3K":
    /*!**************************************************!*\
      !*** ./src/app/pages/wizard/wizard.component.ts ***!
      \**************************************************/

    /*! exports provided: WizardComponent */

    /***/
    function Hq3K(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "WizardComponent", function () {
        return WizardComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_wizard_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./wizard.component.html */
      "XFc7");
      /* harmony import */


      var _wizard_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./wizard.component.scss */
      "XiRL");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var WizardComponent = /*#__PURE__*/function () {
        function WizardComponent() {
          _classCallCheck(this, WizardComponent);

          this.currentStep = 0;
          this.currentStep2 = 1;
        }

        _createClass(WizardComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "myOnStepClick",
          value: function myOnStepClick(i) {
            console.log("MyOnStepClick", i);
            this.currentStep++;
          }
        }, {
          key: "myOnStepClick2",
          value: function myOnStepClick2(i) {
            console.log("MyOnStepClick", i);
          }
        }]);

        return WizardComponent;
      }();

      WizardComponent.ctorParameters = function () {
        return [];
      };

      WizardComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "app-wizard",
        template: _raw_loader_wizard_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_wizard_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], WizardComponent);
      /***/
    },

    /***/
    "IvZl":
    /*!*************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/inputText/text-input-info.component.html ***!
      \*************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function IvZl(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"prefix-suffix-icon-input\">\n  <h4>With prefix and suffix icons</h4>\n  <dxc-input-text\n    label=\"Input label\"\n    suffixIconSrc=\"./assets/images/home.svg\"\n    prefixIconSrc=\"./assets/images/home.svg\"\n    [value]=\"inputValue\"\n    (onChange)=\"onChange($event)\"\n    [autocompleteOptions]=\"autocompleteAsync\"\n  >\n    <dxc-input-prefix-icon (onClickPrefix)=\"onPrefixClick()\">\n      <svg\n        xmlns=\"http://www.w3.org/2000/svg\"\n        width=\"24\"\n        height=\"24\"\n        viewBox=\"0 0 24 24\"\n      >\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n        <path\n          d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n        />\n      </svg>\n    </dxc-input-prefix-icon>\n    <dxc-input-suffix-icon (onClickSuffix)=\"onSuffixClick()\">\n      <svg\n        xmlns=\"http://www.w3.org/2000/svg\"\n        width=\"24\"\n        height=\"24\"\n        viewBox=\"0 0 24 24\"\n      >\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n        <path\n          d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n        />\n      </svg>\n    </dxc-input-suffix-icon>\n  </dxc-input-text>\n</div>\n<div className=\"test-case\" id=\"prefix-icon-input\">\n  <h4>With prefix icon</h4>\n  <dxc-input-text\n    label=\"Surname\"\n    prefixIconSrc=\"./assets/images/home.svg\"\n    [autocompleteOptions]=\"options\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"suffix-icon-input\">\n  <h4>With suffix icon</h4>\n  <dxc-input-text\n    label=\"Input label\"\n    suffixIconSrc=\"./assets/images/home.svg\"\n    [value]=\"inputValue\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"assistive-text-input\">\n  <h4>With assistive text</h4>\n  <dxc-input-text\n    label=\"Input label\"\n    [value]=\"inputValue\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"without-label-input\">\n  <h4>Without label</h4>\n  <dxc-input-text\n    [value]=\"inputValue\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"without-assistive-text-label-input\">\n  <h4>Without assistive text and label</h4>\n  <dxc-input-text\n    [(value)]=\"inputValue\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"disabled-input\">\n  <h4>Disabled input text</h4>\n  <dxc-input-text\n    label=\"Input label\"\n    [value]=\"inputValue\"\n    disabled=\"true\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-input-text>\n</div>\n\n<div className=\"test-case\" id=\"required-input\">\n  <h4>Required input text</h4>\n  <dxc-input-text\n    label=\"Input label\"\n    [value]=\"inputValue\"\n    required=\"true\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n    margin=\"medium\"\n  ></dxc-input-text>\n</div>\n\n<div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"small-label-text\">\n    <h5>Small size - Label and assistive text max size</h5>\n    <dxc-input-text\n      label=\"Label \"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive\"\n      (onChange)=\"onChange($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"small-min-size\">\n    <h5>Small size - Label, assistive text and value min size</h5>\n    <dxc-input-text\n      label=\"Label i\"\n      value=\"Input i\"\n      assistiveText=\"assistive t\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"small-label-text-value\">\n    <h5>Small size - Label, assistive text and value max size</h5>\n    <dxc-input-text\n      label=\"Input\"\n      value=\"Input\"\n      assistiveText=\"assistive\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"small-max-size-prefix\">\n    <h5>Small size - Value max size with prefix</h5>\n    <dxc-input-text\n      value=\"I\"\n      prefix=\"pre\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"small-max-size-suffix\">\n    <h5>Small size - Value max size with suffix</h5>\n    <dxc-input-text\n      value=\"I\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"small-max-size-prefix-suffix\">\n    <h5>Small size - Value max size with prefix and suffix</h5>\n    <dxc-input-text\n      value=\"\"\n      prefix=\"pre\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"small\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-label-text\">\n    <h5>Medium size - Label and assistive text max size</h5>\n    <dxc-input-text\n      label=\"Input label input label input lab\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text assistive text assistive text\"\n      (onChange)=\"onChange($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-label-text-value\">\n    <h5>Medium size - Label, assistive text and value max size</h5>\n    <dxc-input-text\n      label=\"Input label input label input lab\"\n      value=\"Input value input value input val\"\n      assistiveText=\"assistive text assistive text assistive text\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-min-size\">\n    <h5>Medium size - Label, assistive text and value min size</h5>\n    <dxc-input-text\n      label=\"Input label input label input labe\"\n      value=\"Input value input value input valu\"\n      assistiveText=\"assistive text assistive text assistive text a\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-max-size-prefix\">\n    <h5>Medium size - Value max size with prefix</h5>\n    <dxc-input-text\n      value=\"Input value input value inp\"\n      prefix=\"pre\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-max-size-suffix\">\n    <h5>Medium size - Value max size with suffix</h5>\n    <dxc-input-text\n      value=\"Input value input value inp\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"(onSuffixClick)\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"medium-max-size-preffix-suffix\">\n    <h5>Medium size - Value max size with prefix and suffix</h5>\n    <dxc-input-text\n      value=\"Input value input valu\"\n      prefix=\"pre\"\n      suffix=\"suf\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"medium\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-label-text\">\n    <h5>Large size - Label and assistive text max size</h5>\n    <dxc-input-text\n      label=\"Input label example input input input input input input input in\"\n      value=\"Input value input value input value input value input value input\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive tex\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-label-text-value\">\n    <h5>Large size - Label, assistive text and value max size</h5>\n    <dxc-input-text\n      label=\"Input label input label input label input label input label input l\"\n      value=\"Input value input value input value input value input value input\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive tex\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-min-size\">\n    <h5>Large size - Label, assistive text and value min size</h5>\n    <dxc-input-text\n      label=\"Input label input label input label input label input label input la\"\n      value=\"Input value input value input value input value input value input v\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive text\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-max-size-prefix\">\n    <h5>Large size - Value max size with prefix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input value i\"\n      prefix=\"pre\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-max-size-suffix\">\n    <h5>Large size - Value max size with suffix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input value i\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"large-max-size-prefix-suffix\">\n    <h5>Large size - Value max size with prefix and suffix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input v\"\n      prefix=\"pre\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"large\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-label-text\">\n    <h5>FillParent size - Label and assistive text max size</h5>\n    <dxc-input-text\n      label=\"Input label example input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input i\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistiv\"\n      (onChange)=\"onChange($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-label-text-value\">\n    <h5>FillParent size - Label, assistive text and value max line</h5>\n    <dxc-input-text\n      label=\"Input label example input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input i\"\n      value=\"Input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value i\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistiv\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-min-size\">\n    <h5>FillParent size - Label, assistive text and value min line</h5>\n    <dxc-input-text\n      label=\"Input label example input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input input in\"\n      value=\"Input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value in\"\n      assistiveText=\"assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-max-size-prefix\">\n    <h5>FillParent size - Value max size with prefix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input va\"\n      prefix=\"pre\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-max-size-suffix\">\n    <h5>FillParent size - Value max size with suffix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input v\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-max-size-prefix-suffix\">\n    <h5>FillParent size - Value max size with prefix and suffix</h5>\n    <dxc-input-text\n      value=\"Input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value input value in\"\n      prefix=\"pre\"\n      suffix=\"suf\"\n      (onClickSuffix)=\"onSuffixClick()\"\n      (onClickPrefix)=\"onPrefixClick()\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      size=\"fillParent\"\n    ></dxc-input-text>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"xxsmall\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"xsmall\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"small\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"large\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"xlarge\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"xxlarge\"\n    ></dxc-input-text>\n  </div>\n\n  <div className=\"test-case-controlled\" id=\"xxlarge-margin\">\n    <h5>Uncontrolled</h5>\n    <dxc-input-text\n      label=\"Input label\"\n      assistiveText=\"assistive text\"\n      margin=\"xxlarge\"\n      (onChange)=\"onChangeUncontrolled($event)\"\n      (onBlur)=\"onBlur($event)\"\n    ></dxc-input-text>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "JERj":
    /*!*******************************************************!*\
      !*** ./src/app/pages/radio/radio-info.component.scss ***!
      \*******************************************************/

    /*! exports provided: default */

    /***/
    function JERj(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3JhZGlvL3JhZGlvLWluZm8uY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "JFiL":
    /*!***************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/spinner/spinner.component.html ***!
      \***************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function JFiL(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"label-spinner\">\n  <h4>With label </h4>\n  <dxc-spinner label=\"loading\" showValue=\"true\" value=\"50\" ></dxc-spinner>\n</div>\n\n<div>\n  <h4>Modes</h4>\n  <div className=\"test-case\" id=\"large-mode\">\n    <h5>Large</h5>\n    <dxc-spinner mode=\"large\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n\n  <div className=\"test-case\" id=\"small-mode\">\n    <h5>Small</h5>\n    <dxc-spinner mode=\"small\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-spinner margin=\"xxsmall\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-spinner margin=\"xsmall\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-spinner margin=\"small\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-spinner margin=\"medium\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-spinner margin=\"large\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-spinner margin=\"xlarge\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-spinner margin=\"xxlarge\" showValue=\"true\" value=\"66\" ></dxc-spinner>\n  </div>\n</div>";
      /***/
    },

    /***/
    "KTRf":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/select/select-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function KTRf(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <!-- <h4>Uncontrolled Select</h4>\n  <div className=\"test-case\" id=\"uncontrolled\">\n    <dxc-select\n      (onChange)=\"onUncontrolledChange($event)\"\n      label=\"Uncontrolled\"\n      [options]=\"optionsWithIconAndLabels\"\n      size=\"medium\"\n      margin=\"xsmall\"\n      assistiveText=\"Assistive text\"\n    ></dxc-select>\n  </div>\n  <h4>Compund select</h4> -->\n\n  <div>\n    <dxc-select\n      label=\"label \"\n      multiple=\"true\"\n      margin=\"medium\"\n      iconPosition=\"after\"\n      size=\"large\"\n    >\n      <dxc-select-option value=\"option1\" label=\"Sushi\"\n        ><dxc-option-icon\n          ><svg\n            xmlns=\"http://www.w3.org/2000/svg\"\n            width=\"24\"\n            height=\"24\"\n            viewBox=\"0 0 24 24\"\n          >\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n            <path\n              d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n            /></svg></dxc-option-icon\n      ></dxc-select-option>\n      <dxc-select-option value=\"option2\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option3\" label=\"Burritos\"></dxc-select-option>\n    </dxc-select>\n  </div>\n\n  <div>\n    <dxc-select\n      label=\"label label labe label\"\n      (onChange)=\"onMultipleChange($event)\"\n      [value]=\"multipleValue\"\n      multiple=\"true\"\n    >\n      <dxc-select-option value=\"option21\" label=\"Sushi\"></dxc-select-option>\n      <dxc-select-option value=\"option22\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option23\" label=\"Burritos\"></dxc-select-option>\n    </dxc-select>\n  </div>\n\n  <div>\n    <dxc-select\n      label=\"label label labe label\"\n      assistiveText=\"assistiveText\"\n      (onChange)=\"onMultipleChange($event)\"\n      [value]=\"multipleValue\"\n      multiple=\"true\"\n    >\n      <dxc-select-option value=\"option21\" label=\"Sushi\"></dxc-select-option>\n      <dxc-select-option value=\"option22\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option23\" label=\"Burritos\"></dxc-select-option>\n    </dxc-select>\n  </div>\n\n  <div>\n    <dxc-select\n      label=\"label\"\n      assistiveText=\"assistiveText\"\n      (onChange)=\"onChange($event)\"\n      [value]=\"value\"\n    >\n      <dxc-select-option value=\"option31\" label=\"Sushi\"\n        ><dxc-option-icon\n          ><svg\n            xmlns=\"http://www.w3.org/2000/svg\"\n            width=\"24\"\n            height=\"24\"\n            viewBox=\"0 0 24 24\"\n          >\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n            <path\n              d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n            /></svg></dxc-option-icon\n      ></dxc-select-option>\n      <dxc-select-option value=\"option32\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option33\" label=\"Burritos\"></dxc-select-option>\n    </dxc-select>\n  </div>\n\n  <div>\n    <dxc-select label=\"label\" assistiveText=\"assistiveText\">\n      <dxc-select-option value=\"option41\" label=\"Sushi\">\n        <dxc-option-icon>\n          <svg\n            xmlns=\"http://www.w3.org/2000/svg\"\n            width=\"24\"\n            height=\"24\"\n            viewBox=\"0 0 24 24\"\n          >\n            <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n            <path\n              d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n            /></svg></dxc-option-icon\n      ></dxc-select-option>\n      <dxc-select-option value=\"option42\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option43\" label=\"Burritos\"></dxc-select-option>\n    </dxc-select>\n  </div>\n\n  <div>\n    <h4>Disabled</h4>\n    <dxc-select\n      label=\"label label labe label\"\n      assistiveText=\"assistiveText\"\n      (onChange)=\"onMultipleChange($event)\"\n      [value]=\"multipleValue\"\n      multiple=\"true\"\n      disabled\n    >\n      <dxc-select-option value=\"option21\" label=\"Sushi\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option22\" label=\"Pizza\" disabled></dxc-select-option>\n      <dxc-select-option value=\"option23\" label=\"Burritos\" disabled></dxc-select-option>\n    </dxc-select>\n  </div>\n\n\n  <!-- <div className=\"test-case\" id=\"multiple-uncontrolled\">\n    <h4>Multiple Uncontrolled Select</h4>\n    <dxc-select\n      (onChange)=\"onMultipleUncontrolledChange($event)\"\n      multiple=\"true\"\n      size=\"medium\"\n      label=\"Multiple Uncontrolled\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"small-size\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Small\"\n      [options]=\"optionsWithIcon\"\n      size=\"small\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"medium-size\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Medium\"\n      [options]=\"optionsWithIconAndLabels\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"large-size\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Large\"\n      [options]=\"optionsWithIconAndLabels\"\n      size=\"large\"\n      margin=\"xsmall\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Fill Parent\"\n      [options]=\"optionsWithIcon\"\n      size=\"fillParent\"\n    ></dxc-select>\n  </div>\n</div>\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"xxSmall margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"xxsmall\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"xSmall margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"xsmall\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Small margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"small\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Medium margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"medium\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"Large margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"large\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"xLarge margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"xlarge\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      label=\"xxLarge margin\"\n      [options]=\"optionsWithIconAndLabels\"\n      margin=\"xxlarge\"\n    ></dxc-select>\n  </div>\n</div>\n<div>\n  <div className=\"test-case\" id=\"Medium-max-label-size-oneline\">\n    <h4>Medium select - Max label size in one line</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      size=\"medium\"\n      label=\"MaximumSizeForMultilineLabel1\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Medium-min-label-size-multiline\">\n    <h4>Medium select - Min label size in multi line</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      size=\"medium\"\n      label=\"Maximum Size For Multiline Label12\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-max-label-size-oneline\">\n    <h4>Large select - Max label size in one line</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      size=\"large\"\n      label=\"Large size example label one single line select component select1\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-min-label-size-multiline\">\n    <h4>Large select - Min label size in multi line</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      [value]=\"inputValue\"\n      size=\"large\"\n      label=\"Large size example label one single line select component select12\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Medium-select-max-size-selected-item-oneline\">\n    <h4>Medium select - Max size selected option label oneline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"4\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Medium-select-min-size-selected-item-multiline\"\n  >\n    <h4>Medium select - Min size selected option label multiline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"5\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-select-max-size-selected-item-oneline\">\n    <h4>Large select - Max size selected option label oneline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"7\"\n      size=\"large\"\n      label=\"Large Select\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-select-min-size-selected-item-multiline\">\n    <h4>Large select - Min size selected option label multiline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"6\"\n      size=\"large\"\n      label=\"Large Select\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Medium-select-Max-label-size-oneline-Icon-Before&Label\"\n  >\n    <h4>\n      Medium select - Icon and label - Max label size oneline (Icon Before)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"4\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      iconPosition=\"before\"\n      [options]=\"optionsWithIconAndLabelsMinLongOneLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Medium-select-Min-label-size-multiline-Icon-Before&Label-Multiline\"\n  >\n    <h4>\n      Medium select - Icon and label - Min label size multiline (Icon Before)\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"2\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      iconPosition=\"before\"\n      [options]=\"optionsWithIconAndLabelsMaxLongMultiLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Large-select-Max-label-size-oneline-Icon-Before&Label\"\n  >\n    <h4>\n      Large select - Icon and label - Max label size oneline (Icon Before)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"3\"\n      size=\"large\"\n      label=\"Large Select\"\n      iconPosition=\"before\"\n      [options]=\"optionsWithIconAndLabelsMinLongOneLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Large-select-Min-label-size-multiline-Icon-Before&Label\"\n  >\n    <h4>\n      Large select - Icon and label - Min label size multiline (Icon Before)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"3\"\n      size=\"large\"\n      label=\"Large Select\"\n      iconPosition=\"before\"\n      [options]=\"optionsWithIconAndLabelsMaxLongMultiLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Medium-select-Max-label-size-oneline-Icon-after&Label\"\n  >\n    <h4>\n      Medium select - Icon and label - Max label size oneline (Icon After)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"5\"\n      iconPosition=\"after\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      [options]=\"optionsWithIconAndLabelsMinLongOneLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Medium-select-Min-label-size-multiline-Icon-after&Label-Multiline\"\n  >\n    <h4>\n      Medium select - Icon and label - Min label size multiline (Icon After)\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"2\"\n      iconPosition=\"after\"\n      size=\"medium\"\n      label=\"Medium Select\"\n      [options]=\"optionsWithIconAndLabelsMaxLongMultiLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Large-select-Max-label-size-oneline-Icon-after&Label\"\n  >\n    <h4>\n      Large select - Icon and label - Max label size oneline (Icon After)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"3\"\n      iconPosition=\"after\"\n      size=\"large\"\n      label=\"Large Select\"\n      [options]=\"optionsWithIconAndLabelsMinLongOneLine\"\n    ></dxc-select>\n  </div>\n  <div\n    className=\"test-case\"\n    id=\"Large-select-min-label-size-multiline-Icon-after&Label\"\n  >\n    <h4>\n      Large select - Icon and label - Min label size multiline (Icon After)\" \"\n    </h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"3\"\n      iconPosition=\"after\"\n      size=\"large\"\n      label=\"Large Select\"\n      [options]=\"optionsWithIconAndLabelsMaxLongMultiLine\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Medium-select-Max-label-size-oneline\">\n    <h4>Medium select - Only label - Max label size oneline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      iconPosition=\"after\"\n      size=\"medium\"\n      label=\"Medium Select max max max\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Medium-select-Min-label-size-multiline\">\n    <h4>Medium select - Only label - Min label size multiline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      iconPosition=\"after\"\n      size=\"medium\"\n      label=\"Medium Select max max max1\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-select-Max-label-size-oneline\">\n    <h4>Large select - Only label - Max label size oneline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      iconPosition=\"after\"\n      size=\"large\"\n      label=\"Large Select max max max max max max max max max m1\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"Large-select-Min-label-size-multiline\">\n    <h4>Large select - Only label - Min label size multiline</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      iconPosition=\"after\"\n      size=\"large\"\n      label=\"Large Select max max max max max max max max max m1234\"\n      [options]=\"longOptionLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"multiple-icons&labels\">\n    <h4>Multiple select labels and icons selected</h4>\n    <dxc-select\n      (onChange)=\"onMultipleChange($event)\"\n      [value]=\"multipleSelected\"\n      multiple=\"true\"\n      size=\"medium\"\n      label=\"Multiple Labels\"\n      [options]=\"optionsWithIconAndLabels\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"multiple icons\">\n    <h4>Multiple select only icons selected</h4>\n    <dxc-select\n      (onChange)=\"onMultipleChange($event)\"\n      [value]=\"multipleSelected\"\n      multiple=\"true\"\n      size=\"medium\"\n      label=\"Multiple Icons\"\n      [options]=\"optionsWithIcon\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"mandatory-no-value\">\n    <h4>Mandatory select</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      required=\"true\"\n      size=\"medium\"\n      label=\"Multiple no value\"\n      [options]=\"optionsWithIcon\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"mandatory-with-value\">\n    <h4>Mandatory select with selected option</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"1\"\n      required=\"true\"\n      size=\"medium\"\n      label=\"Mandatory Icons\"\n      [options]=\"optionsWithIcon\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"disabled-no-value\">\n    <h4>disabled select</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"1\"\n      disabled=\"true\"\n      size=\"medium\"\n      label=\"Disabled Icons\"\n      [options]=\"optionsWithIcon\"\n    ></dxc-select>\n  </div>\n  <div className=\"test-case\" id=\"disabled-with-value\">\n    <h4>disabled select with selected option</h4>\n    <dxc-select\n      (onChange)=\"onChange($event)\"\n      value=\"1\"\n      disabled=\"true\"\n      size=\"medium\"\n      label=\"Disabled Icons\"\n      [options]=\"optionsWithIcon\"\n    ></dxc-select>\n  </div> -->\n</div>\n";
      /***/
    },

    /***/
    "KWYI":
    /*!*******************************************************!*\
      !*** ./src/app/pages/header/header-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: HeaderInfoComponent */

    /***/
    function KWYI(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "HeaderInfoComponent", function () {
        return HeaderInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_header_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./header-info.component.html */
      "BiVq");
      /* harmony import */


      var _header_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./header-info.component.scss */
      "NVtm");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _accordion_accordion_component__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! ../accordion/accordion.component */
      "GMrD");
      /* harmony import */


      var _alert_alert_component__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! ../alert/alert.component */
      "0081");
      /* harmony import */


      var _box_box_component__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(
      /*! ../box/box.component */
      "rOP9");
      /* harmony import */


      var _button_button_info_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(
      /*! ../button/button-info.component */
      "Urs+");
      /* harmony import */


      var _card_card_info_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(
      /*! ../card/card-info.component */
      "Kd+h");
      /* harmony import */


      var _checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(
      /*! ../checkbox/checkbox-info.component */
      "axX4");
      /* harmony import */


      var _date_date_info_component__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(
      /*! ../date/date-info.component */
      "k81G");
      /* harmony import */


      var _dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(
      /*! ../dialog/dialog-info.component */
      "uaw7");
      /* harmony import */


      var _dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(
      /*! ../dropdown/dropdown-info.component */
      "AoQK");
      /* harmony import */


      var _footer_footer_info_component__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(
      /*! ../footer/footer-info.component */
      "Lu30");
      /* harmony import */


      var _inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(
      /*! ../inputText/text-input-info.component */
      "e9hV");
      /* harmony import */


      var _progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(
      /*! ../progressBar/progressBar-info.component */
      "ra27");
      /* harmony import */


      var _radio_radio_info_component__WEBPACK_IMPORTED_MODULE_16__ = __webpack_require__(
      /*! ../radio/radio-info.component */
      "kLFc");
      /* harmony import */


      var _select_select_info_component__WEBPACK_IMPORTED_MODULE_17__ = __webpack_require__(
      /*! ../select/select-info.component */
      "6GPg");
      /* harmony import */


      var _slider_slider_info_component__WEBPACK_IMPORTED_MODULE_18__ = __webpack_require__(
      /*! ../slider/slider-info.component */
      "/Ta7");
      /* harmony import */


      var _spinner_spinner_component__WEBPACK_IMPORTED_MODULE_19__ = __webpack_require__(
      /*! ../spinner/spinner.component */
      "8LE0");
      /* harmony import */


      var _switch_switch_info_component__WEBPACK_IMPORTED_MODULE_20__ = __webpack_require__(
      /*! ../switch/switch-info.component */
      "hrMF");
      /* harmony import */


      var _table_table_info_component__WEBPACK_IMPORTED_MODULE_21__ = __webpack_require__(
      /*! ../table/table-info.component */
      "5cYm");
      /* harmony import */


      var _tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_22__ = __webpack_require__(
      /*! ../tabs/tabs-info.component */
      "Wydo");
      /* harmony import */


      var _tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_23__ = __webpack_require__(
      /*! ../tabbed-section/tabbed-section.component */
      "9cCC");
      /* harmony import */


      var _tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_24__ = __webpack_require__(
      /*! ../tag-info/tag-info.component */
      "bcK3");
      /* harmony import */


      var _all_all_component__WEBPACK_IMPORTED_MODULE_25__ = __webpack_require__(
      /*! ../all/all.component */
      "AGRn");
      /* harmony import */


      var _dxc_ngx_cdk_src_lib_dxc_upload_dxc_upload_component__WEBPACK_IMPORTED_MODULE_26__ = __webpack_require__(
      /*! ../../../../../dxc-ngx-cdk/src/lib/dxc-upload/dxc-upload.component */
      "WoHz");

      var HeaderInfoComponent_1;
      _dxc_ngx_cdk_src_lib_dxc_upload_dxc_upload_component__WEBPACK_IMPORTED_MODULE_26__["DxcUploadComponent"];

      var HeaderInfoComponent = HeaderInfoComponent_1 = /*#__PURE__*/function () {
        function HeaderInfoComponent() {
          _classCallCheck(this, HeaderInfoComponent);

          this.options = [{
            value: 1,
            label: "Facebook"
          }, {
            value: 2,
            label: "Twitter"
          }, {
            value: 3,
            label: "Linkedin"
          }];
          this.components = [{
            name: 'Accordion',
            route: 'accordion',
            component: _accordion_accordion_component__WEBPACK_IMPORTED_MODULE_4__["AccordionComponent"]
          }, {
            name: 'Alert',
            route: 'alert',
            component: _alert_alert_component__WEBPACK_IMPORTED_MODULE_5__["AlertComponent"]
          }, {
            name: 'Box',
            route: 'box',
            component: _box_box_component__WEBPACK_IMPORTED_MODULE_6__["BoxComponent"]
          }, {
            name: 'Button',
            route: 'button',
            component: _button_button_info_component__WEBPACK_IMPORTED_MODULE_7__["ButtonInfoComponent"]
          }, {
            name: 'Card',
            route: 'card',
            component: _card_card_info_component__WEBPACK_IMPORTED_MODULE_8__["CardInfoComponent"]
          }, {
            name: 'Checkbox',
            route: 'checkbox',
            component: _checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_9__["CheckboxInfoComponent"]
          }, {
            name: 'Date',
            route: 'date',
            component: _date_date_info_component__WEBPACK_IMPORTED_MODULE_10__["DateInfoComponent"]
          }, {
            name: 'Dialog',
            route: 'dialog',
            component: _dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_11__["DialogInfoComponent"]
          }, {
            name: 'Dropdown',
            route: 'dropdown',
            component: _dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_12__["DropdownInfoComponent"]
          }, {
            name: 'Footer',
            route: 'footer',
            component: _footer_footer_info_component__WEBPACK_IMPORTED_MODULE_13__["FooterInfoComponent"]
          }, {
            name: 'Header',
            route: 'header',
            component: HeaderInfoComponent_1
          }, {
            name: 'Input Text',
            route: 'input_text',
            component: _inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_14__["TextInputInfoComponent"]
          }, {
            name: 'Progress Bar',
            route: 'progress',
            component: _progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_15__["ProgressInfoComponent"]
          }, {
            name: 'Radio',
            route: 'radio',
            component: _radio_radio_info_component__WEBPACK_IMPORTED_MODULE_16__["RadioInfoComponent"]
          }, {
            name: 'Select',
            route: 'select',
            component: _select_select_info_component__WEBPACK_IMPORTED_MODULE_17__["SelectInfoComponent"]
          }, {
            name: 'Slider',
            route: 'slider',
            component: _slider_slider_info_component__WEBPACK_IMPORTED_MODULE_18__["SliderInfoComponent"]
          }, {
            name: 'Spinner',
            route: 'spinner',
            component: _spinner_spinner_component__WEBPACK_IMPORTED_MODULE_19__["SpinnerInfoComponent"]
          }, {
            name: 'Switch',
            route: 'switch',
            component: _switch_switch_info_component__WEBPACK_IMPORTED_MODULE_20__["SwitchInfoComponent"]
          }, {
            name: 'Table',
            route: 'table',
            component: _table_table_info_component__WEBPACK_IMPORTED_MODULE_21__["TableInfoComponent"]
          }, {
            name: 'Tabs',
            route: 'tabs',
            component: _tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_22__["TabsInfoComponent"]
          }, {
            name: 'TabbedSection',
            route: 'tabbedSection',
            component: _tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_23__["TabbedSectionComponent"]
          }, {
            name: 'Tags',
            route: 'tags',
            component: _tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_24__["TagInfoComponent"]
          }, {
            name: 'Upload',
            route: 'upload',
            component: _dxc_ngx_cdk_src_lib_dxc_upload_dxc_upload_component__WEBPACK_IMPORTED_MODULE_26__["DxcUploadComponent"]
          }, {
            name: 'All',
            route: 'all',
            component: _all_all_component__WEBPACK_IMPORTED_MODULE_25__["AllComponent"]
          }];
          this.selected = true;
          this.paddingXxSmall = {
            right: "xxsmall"
          };
          this.paddingXSmall = {
            right: "xsmall"
          };
          this.paddingSmall = {
            right: "small"
          };
          this.paddingMedium = {
            right: "medium"
          };
          this.paddingLarge = {
            right: "large"
          };
          this.paddingXLarge = {
            right: "xlarge"
          };
          this.paddingXxLarge = {
            right: "xxlarge"
          };
          this.underlined = true;
        }

        _createClass(HeaderInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {//Called after the constructor, initializing input properties, and the first call to ngOnChanges.
            //Add 'implements OnInit' to the class.
          }
        }, {
          key: "ngOnChanges",
          value: function ngOnChanges(changes) {//Called before any other lifecycle hook. Use it to inject dependencies, but avoid any serious work here.
            //Add '${implements OnChanges}' to the class.
          }
        }]);

        return HeaderInfoComponent;
      }();

      HeaderInfoComponent.ctorParameters = function () {
        return [];
      };

      HeaderInfoComponent = HeaderInfoComponent_1 = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'header-info',
        template: _raw_loader_header_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_header_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], HeaderInfoComponent);
      /***/
    },

    /***/
    "Kd+h":
    /*!***************************************************!*\
      !*** ./src/app/pages/card/card-info.component.ts ***!
      \***************************************************/

    /*! exports provided: CardInfoComponent */

    /***/
    function KdH(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "CardInfoComponent", function () {
        return CardInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_card_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./card-info.component.html */
      "ZKC9");
      /* harmony import */


      var _card_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./card-info.component.scss */
      "Boqy");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var CardInfoComponent = /*#__PURE__*/function () {
        function CardInfoComponent() {
          _classCallCheck(this, CardInfoComponent);

          this.iceCream = "../assets/images/ice-cream.jpg";
          this.twitterIcon = "../assets/images/twitter.svg";
          this.outlined = true;
          this.imageCover = true;
        }

        _createClass(CardInfoComponent, [{
          key: "onClick",
          value: function onClick() {}
        }]);

        return CardInfoComponent;
      }();

      CardInfoComponent.ctorParameters = function () {
        return [];
      };

      CardInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'card-info',
        template: _raw_loader_card_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_card_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], CardInfoComponent);
      /***/
    },

    /***/
    "Lci4":
    /*!*****************************************************!*\
      !*** ../dxc-ngx-cdk/src/lib/theme/theme.service.ts ***!
      \*****************************************************/

    /*! exports provided: ThemeService */

    /***/
    function Lci4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ThemeService", function () {
        return ThemeService;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ThemeService = /*#__PURE__*/function () {
        function ThemeService() {
          _classCallCheck(this, ThemeService);

          this.themeChange = new _angular_core__WEBPACK_IMPORTED_MODULE_1__["EventEmitter"]();
          this.theme = {};
        }

        _createClass(ThemeService, [{
          key: "getTheme",
          value: function getTheme() {
            return this.theme;
          }
        }, {
          key: "registerTheme",
          value: function registerTheme(theme) {
            this.theme = theme;
            this.themeChange.emit(theme);
          }
        }]);

        return ThemeService;
      }();

      ThemeService.ctorParameters = function () {
        return [];
      };

      ThemeService = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_1__["Injectable"])(), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ThemeService);
      /***/
    },

    /***/
    "Low4":
    /*!*************************************************************!*\
      !*** ./src/app/pages/textarea/textarea-info.component.scss ***!
      \*************************************************************/

    /*! exports provided: default */

    /***/
    function Low4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RleHRhcmVhL3RleHRhcmVhLWluZm8uY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "Lu30":
    /*!*******************************************************!*\
      !*** ./src/app/pages/footer/footer-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: FooterInfoComponent */

    /***/
    function Lu30(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "FooterInfoComponent", function () {
        return FooterInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_footer_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./footer-info.component.html */
      "xQFK");
      /* harmony import */


      var _footer_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./footer-info.component.scss */
      "mzOX");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var FooterInfoComponent = function FooterInfoComponent() {
        _classCallCheck(this, FooterInfoComponent);

        this.social = [{
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }];
        this.socialLarge = [{
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          logoSrc: "./assets/images/linkedin.svg"
        }, {
          href: "https://twitter.com/dxctechnology",
          logoSrc: "./assets/images/twitter.svg"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          logoSrc: "./assets/images/facebook.svg"
        }];
        this.bottom = [{
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook"
        }];
        this.bottomLarge = [{
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin1"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter1"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook1"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin2"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter2"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook2"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin3"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter3"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook3"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin4"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter4"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook4"
        }, {
          href: "https://www.linkedin.com/company/dxctechnology",
          text: "Linkedin5"
        }, {
          href: "https://twitter.com/dxctechnology",
          text: "Twitter5"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook5"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook6"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook7"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook6"
        }, {
          href: "https://www.facebook.com/DXCTechnology/",
          text: "Facebook7"
        }];
      };

      FooterInfoComponent.ctorParameters = function () {
        return [];
      };

      FooterInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'footer-info',
        template: _raw_loader_footer_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_footer_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], FooterInfoComponent);
      /***/
    },

    /***/
    "M+2j":
    /*!*****************************************************!*\
      !*** ./src/app/pages/link/link-info.component.scss ***!
      \*****************************************************/

    /*! exports provided: default */

    /***/
    function M2j(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2xpbmsvbGluay1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "MROq":
    /*!*********************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/moment/locale sync ^\.\/.*$ ***!
      \*********************************************************************************************************************************/

    /*! no static exports found */

    /***/
    function MROq(module, exports, __webpack_require__) {
      var map = {
        "./af": "8GSH",
        "./af.js": "8GSH",
        "./ar": "NcOb",
        "./ar-dz": "1ors",
        "./ar-dz.js": "1ors",
        "./ar-kw": "Sc1Y",
        "./ar-kw.js": "Sc1Y",
        "./ar-ly": "GzvP",
        "./ar-ly.js": "GzvP",
        "./ar-ma": "hH25",
        "./ar-ma.js": "hH25",
        "./ar-sa": "u2jB",
        "./ar-sa.js": "u2jB",
        "./ar-tn": "5Mza",
        "./ar-tn.js": "5Mza",
        "./ar.js": "NcOb",
        "./az": "ZVVJ",
        "./az.js": "ZVVJ",
        "./be": "kQaN",
        "./be.js": "kQaN",
        "./bg": "+n5x",
        "./bg.js": "+n5x",
        "./bm": "TTiN",
        "./bm.js": "TTiN",
        "./bn": "aIF2",
        "./bn-bd": "lTqY",
        "./bn-bd.js": "lTqY",
        "./bn.js": "aIF2",
        "./bo": "QWb5",
        "./bo.js": "QWb5",
        "./br": "iQoZ",
        "./br.js": "iQoZ",
        "./bs": "EL7g",
        "./bs.js": "EL7g",
        "./ca": "vd/2",
        "./ca.js": "vd/2",
        "./cs": "K+3W",
        "./cs.js": "K+3W",
        "./cv": "Jt3X",
        "./cv.js": "Jt3X",
        "./cy": "sWi3",
        "./cy.js": "sWi3",
        "./da": "YcFX",
        "./da.js": "YcFX",
        "./de": "BKZ+",
        "./de-at": "Oq9h",
        "./de-at.js": "Oq9h",
        "./de-ch": "hHY4",
        "./de-ch.js": "hHY4",
        "./de.js": "BKZ+",
        "./dv": "w8Ej",
        "./dv.js": "w8Ej",
        "./el": "tSbB",
        "./el.js": "tSbB",
        "./en-au": "HgyJ",
        "./en-au.js": "HgyJ",
        "./en-ca": "ZyTy",
        "./en-ca.js": "ZyTy",
        "./en-gb": "exaB",
        "./en-gb.js": "exaB",
        "./en-ie": "yKzn",
        "./en-ie.js": "yKzn",
        "./en-il": "TB59",
        "./en-il.js": "TB59",
        "./en-in": "S70V",
        "./en-in.js": "S70V",
        "./en-nz": "iDxo",
        "./en-nz.js": "iDxo",
        "./en-sg": "zS0P",
        "./en-sg.js": "zS0P",
        "./eo": "4bvN",
        "./eo.js": "4bvN",
        "./es": "GNPT",
        "./es-do": "R7mU",
        "./es-do.js": "R7mU",
        "./es-mx": "FkqR",
        "./es-mx.js": "FkqR",
        "./es-us": "Nstw",
        "./es-us.js": "Nstw",
        "./es.js": "GNPT",
        "./et": "ZOjb",
        "./et.js": "ZOjb",
        "./eu": "kFC9",
        "./eu.js": "kFC9",
        "./fa": "8Cju",
        "./fa.js": "8Cju",
        "./fi": "vcN1",
        "./fi.js": "vcN1",
        "./fil": "3g1g",
        "./fil.js": "3g1g",
        "./fo": "8Ygf",
        "./fo.js": "8Ygf",
        "./fr": "Y8Ij",
        "./fr-ca": "t+Zl",
        "./fr-ca.js": "t+Zl",
        "./fr-ch": "SPXN",
        "./fr-ch.js": "SPXN",
        "./fr.js": "Y8Ij",
        "./fy": "T3MF",
        "./fy.js": "T3MF",
        "./ga": "NowM",
        "./ga.js": "NowM",
        "./gd": "GJYX",
        "./gd.js": "GJYX",
        "./gl": "MdC8",
        "./gl.js": "MdC8",
        "./gom-deva": "QJjq",
        "./gom-deva.js": "QJjq",
        "./gom-latn": "5j0y",
        "./gom-latn.js": "5j0y",
        "./gu": "fY0S",
        "./gu.js": "fY0S",
        "./he": "ACAV",
        "./he.js": "ACAV",
        "./hi": "3WqV",
        "./hi.js": "3WqV",
        "./hr": "OnNk",
        "./hr.js": "OnNk",
        "./hu": "EQmw",
        "./hu.js": "EQmw",
        "./hy-am": "MNf7",
        "./hy-am.js": "MNf7",
        "./id": "0yow",
        "./id.js": "0yow",
        "./is": "TmOJ",
        "./is.js": "TmOJ",
        "./it": "xD/0",
        "./it-ch": "foQf",
        "./it-ch.js": "foQf",
        "./it.js": "xD/0",
        "./ja": "jOnb",
        "./ja.js": "jOnb",
        "./jv": "lOtj",
        "./jv.js": "lOtj",
        "./ka": "BAN/",
        "./ka.js": "BAN/",
        "./kk": "iNiw",
        "./kk.js": "iNiw",
        "./km": "TUxt",
        "./km.js": "TUxt",
        "./kn": "hQzt",
        "./kn.js": "hQzt",
        "./ko": "ZNZT",
        "./ko.js": "ZNZT",
        "./ku": "S0Tg",
        "./ku.js": "S0Tg",
        "./ky": "JO+T",
        "./ky.js": "JO+T",
        "./lb": "vn/h",
        "./lb.js": "vn/h",
        "./lo": "gnIm",
        "./lo.js": "gnIm",
        "./lt": "6PD3",
        "./lt.js": "6PD3",
        "./lv": "YKe2",
        "./lv.js": "YKe2",
        "./me": "d3TR",
        "./me.js": "d3TR",
        "./mi": "hTlv",
        "./mi.js": "hTlv",
        "./mk": "ffVN",
        "./mk.js": "ffVN",
        "./ml": "ejL1",
        "./ml.js": "ejL1",
        "./mn": "RIsM",
        "./mn.js": "RIsM",
        "./mr": "CPJk",
        "./mr.js": "CPJk",
        "./ms": "d5Hy",
        "./ms-my": "t4T9",
        "./ms-my.js": "t4T9",
        "./ms.js": "d5Hy",
        "./mt": "1KVU",
        "./mt.js": "1KVU",
        "./my": "LsNb",
        "./my.js": "LsNb",
        "./nb": "h+U8",
        "./nb.js": "h+U8",
        "./ne": "2JSI",
        "./ne.js": "2JSI",
        "./nl": "jsZ8",
        "./nl-be": "+h6j",
        "./nl-be.js": "+h6j",
        "./nl.js": "jsZ8",
        "./nn": "mh29",
        "./nn.js": "mh29",
        "./oc-lnc": "zX+o",
        "./oc-lnc.js": "zX+o",
        "./pa-in": "O6bP",
        "./pa-in.js": "O6bP",
        "./pl": "8Bez",
        "./pl.js": "8Bez",
        "./pt": "DDip",
        "./pt-br": "uHm5",
        "./pt-br.js": "uHm5",
        "./pt.js": "DDip",
        "./ro": "baBi",
        "./ro.js": "baBi",
        "./ru": "ecsu",
        "./ru.js": "ecsu",
        "./sd": "e9KM",
        "./sd.js": "e9KM",
        "./se": "CZRU",
        "./se.js": "CZRU",
        "./si": "TO58",
        "./si.js": "TO58",
        "./sk": "K+Lk",
        "./sk.js": "K+Lk",
        "./sl": "QK6v",
        "./sl.js": "QK6v",
        "./sq": "v3Qg",
        "./sq.js": "v3Qg",
        "./sr": "Ndyf",
        "./sr-cyrl": "PGvg",
        "./sr-cyrl.js": "PGvg",
        "./sr.js": "Ndyf",
        "./ss": "2B8G",
        "./ss.js": "2B8G",
        "./sv": "WF5B",
        "./sv.js": "WF5B",
        "./sw": "4VvY",
        "./sw.js": "4VvY",
        "./ta": "dw3T",
        "./ta.js": "dw3T",
        "./te": "4MAb",
        "./te.js": "4MAb",
        "./tet": "/hi0",
        "./tet.js": "/hi0",
        "./tg": "PoVJ",
        "./tg.js": "PoVJ",
        "./th": "OY2w",
        "./th.js": "OY2w",
        "./tk": "zO4H",
        "./tk.js": "zO4H",
        "./tl-ph": "UC+K",
        "./tl-ph.js": "UC+K",
        "./tlh": "cWLW",
        "./tlh.js": "cWLW",
        "./tr": "EqYs",
        "./tr.js": "EqYs",
        "./tzl": "fN8o",
        "./tzl.js": "fN8o",
        "./tzm": "6cYq",
        "./tzm-latn": "pdAN",
        "./tzm-latn.js": "pdAN",
        "./tzm.js": "6cYq",
        "./ug-cn": "J+SV",
        "./ug-cn.js": "J+SV",
        "./uk": "6Olw",
        "./uk.js": "6Olw",
        "./ur": "QNGR",
        "./ur.js": "QNGR",
        "./uz": "hLzJ",
        "./uz-latn": "KqOT",
        "./uz-latn.js": "KqOT",
        "./uz.js": "hLzJ",
        "./vi": "EnIJ",
        "./vi.js": "EnIJ",
        "./x-pseudo": "W7dU",
        "./x-pseudo.js": "W7dU",
        "./yo": "QDhB",
        "./yo.js": "QDhB",
        "./zh-cn": "bjMe",
        "./zh-cn.js": "bjMe",
        "./zh-hk": "JFCg",
        "./zh-hk.js": "JFCg",
        "./zh-mo": "5BRa",
        "./zh-mo.js": "5BRa",
        "./zh-tw": "xBDH",
        "./zh-tw.js": "xBDH"
      };

      function webpackContext(req) {
        var id = webpackContextResolve(req);
        return __webpack_require__(id);
      }

      function webpackContextResolve(req) {
        if (!__webpack_require__.o(map, req)) {
          var e = new Error("Cannot find module '" + req + "'");
          e.code = 'MODULE_NOT_FOUND';
          throw e;
        }

        return map[req];
      }

      webpackContext.keys = function webpackContextKeys() {
        return Object.keys(map);
      };

      webpackContext.resolve = webpackContextResolve;
      module.exports = webpackContext;
      webpackContext.id = "MROq";
      /***/
    },

    /***/
    "NVtm":
    /*!*********************************************************!*\
      !*** ./src/app/pages/header/header-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function NVtm(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "div.dark {\n  background: var(--darkGrey, #666666);\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvaGVhZGVyL2hlYWRlci1pbmZvLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0Usb0NBQUE7QUFDRiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2hlYWRlci9oZWFkZXItaW5mby5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbImRpdi5kYXJrIHtcbiAgYmFja2dyb3VuZDogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xufSJdfQ== */";
      /***/
    },

    /***/
    "OX1d":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/dialog/dialog-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function OX1d(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<dxc-button\n  label=\"Dialog 1\"\n  (onClick)=\"openDialog1()\"\n  margin=\"medium\"\n></dxc-button>\n<dxc-dialog *ngIf=\"visible1\" isCloseVisible=\"true\" (onCloseClick)=\"openDialog1()\">\n  Close Icon\n</dxc-dialog>\n\n<dxc-button\n  label=\"Dialog 2\"\n  (onClick)=\"openDialog2()\"\n  margin=\"medium\"\n></dxc-button>\n<dxc-dialog\n  *ngIf=\"visible2\"\n  padding=\"xxlarge\"\n  (onBackgroundClick)=\"openDialog2()\"\n  [isCloseVisible]=\"visible3\"\n>\n  Overlay close\n</dxc-dialog>\n\n<dxc-button\n  label=\"Dialog 3\"\n  (onClick)=\"openDialog3()\"\n  margin=\"medium\"\n></dxc-button>\n<dxc-dialog *ngIf=\"visible3\" padding=\"xxlarge\" [isCloseVisible]=\"visible2\">\n  <dxc-button\n    label=\"Close\"\n    (onClick)=\"openDialog3()\"\n    margin=\"small\"\n  ></dxc-button>\n</dxc-dialog>\n";
      /***/
    },

    /***/
    "OjkU":
    /*!*****************************************************!*\
      !*** ./src/app/pages/date/date-info.component.scss ***!
      \*****************************************************/

    /*! exports provided: default */

    /***/
    function OjkU(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "div.dark {\n  background: black;\n}\n\n.dark h2 {\n  color: white;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvZGF0ZS9kYXRlLWluZm8uY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDRSxpQkFBQTtBQUNGOztBQUdFO0VBQ0UsWUFBQTtBQUFKIiwiZmlsZSI6InByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvZGF0ZS9kYXRlLWluZm8uY29tcG9uZW50LnNjc3MiLCJzb3VyY2VzQ29udGVudCI6WyJkaXYuZGFyayB7XG4gIGJhY2tncm91bmQ6IGJsYWNrO1xufVxuXG4uZGFyayB7XG4gIGgyIHtcbiAgICBjb2xvcjp3aGl0ZTtcbiAgfVxufSJdfQ== */";
      /***/
    },

    /***/
    "PCsL":
    /*!*********************************************************!*\
      !*** ./src/app/pages/sidenav/sidenav-info.component.ts ***!
      \*********************************************************/

    /*! exports provided: SidenavInfoComponent */

    /***/
    function PCsL(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "SidenavInfoComponent", function () {
        return SidenavInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_sidenav_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./sidenav-info.component.html */
      "sSwc");
      /* harmony import */


      var _sidenav_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./sidenav-info.component.scss */
      "zp7c");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var SidenavInfoComponent = /*#__PURE__*/function () {
        function SidenavInfoComponent() {
          _classCallCheck(this, SidenavInfoComponent);
        }

        _createClass(SidenavInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return SidenavInfoComponent;
      }();

      SidenavInfoComponent.ctorParameters = function () {
        return [];
      };

      SidenavInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'sidenav-info',
        template: _raw_loader_sidenav_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_sidenav_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], SidenavInfoComponent);
      /***/
    },

    /***/
    "Pm4L":
    /*!****************************************************************!*\
      !*** ./src/app/pages/standard/application-info.component.scss ***!
      \****************************************************************/

    /*! exports provided: default */

    /***/
    function Pm4L(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "h2 {\n  padding-left: 10px;\n  padding-top: 10px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvc3RhbmRhcmQvYXBwbGljYXRpb24taW5mby5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFDQTtFQUNFLGtCQUFBO0VBQ0EsaUJBQUE7QUFBRiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3N0YW5kYXJkL2FwcGxpY2F0aW9uLWluZm8uY29tcG9uZW50LnNjc3MiLCJzb3VyY2VzQ29udGVudCI6WyJcbmgyIHtcbiAgcGFkZGluZy1sZWZ0OiAxMHB4O1xuICBwYWRkaW5nLXRvcDogMTBweDtcbn1cbiJdfQ== */";
      /***/
    },

    /***/
    "Q9UC":
    /*!***************************************************!*\
      !*** ./src/app/pages/link/link-info.component.ts ***!
      \***************************************************/

    /*! exports provided: LinkInfoComponent */

    /***/
    function Q9UC(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "LinkInfoComponent", function () {
        return LinkInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_link_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./link-info.component.html */
      "vWt+");
      /* harmony import */


      var _link_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./link-info.component.scss */
      "M+2j");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var LinkInfoComponent = /*#__PURE__*/function () {
        function LinkInfoComponent() {
          _classCallCheck(this, LinkInfoComponent);

          this.inheritColor = true;
          this.newWindow = true;
          this.underlined = true;
          this.disabled = true;
        }

        _createClass(LinkInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return LinkInfoComponent;
      }();

      LinkInfoComponent.ctorParameters = function () {
        return [];
      };

      LinkInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'link-info',
        template: _raw_loader_link_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_link_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], LinkInfoComponent);
      /***/
    },

    /***/
    "QgsV":
    /*!**********************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/checkbox/checkbox-info.component.html ***!
      \**********************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function QgsV(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"uncontrolled\">\n  <h4>Uncontrolled Checkbox</h4>\n  <dxc-checkbox\n    label=\"Checkbox\"\n    (onChange)=\"onUncontrolledChange($event)\"\n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"label-before\">\n  <h4>Label before</h4>\n  <dxc-checkbox \n  [checked]=\"checked\" \n  label=\"Checkbox \" \n  (onChange)=\"onChange($event)\" \n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"label-after\">\n  <h4>Label after</h4>\n  <dxc-checkbox\n    [checked]=\"checked\" \n    label=\"Checkbox\"\n    (onChange)=\"onChange($event)\"\n    labelPosition=\"after\"\n  ></dxc-checkbox>\n</div>\n<div className=\"test-case\" id=\"light-theme\"> \n  <h4>Light theme</h4>\n  <dxc-checkbox\n    [checked]=\"checked\"\n    label=\"Checkbox\"\n    (onChange)=\"onChange()\"\n    labelPosition=\"after\"\n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"color-checked\">\n  <h4>Color checked checkbox</h4>\n  <dxc-checkbox\n    [checked]=\"checked\"\n    label=\"Checkbox\"\n    (onChange)=\"onChange()\"\n    labelPosition=\"after\"\n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"color-unchecked\">\n  <h4>Color unchecked checkbox</h4>\n  <dxc-checkbox\n    [checked]=\"checked\"\n    label=\"Checkbox\"\n    (onChange)=\"onChange()\"\n    labelPosition=\"after\"\n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"disabled-checkbox\">\n  <h4>Disabled checkbox</h4>\n  <dxc-checkbox\n    [checked]=\"checked\"\n    label=\"Checkbox\"\n    (onChange)=\"onChange()\"\n    labelPosition=\"after\"\n    disabled={true}\n  ></dxc-checkbox>\n</div>\n\n<div className=\"test-case\" id=\"required-checkbox\">\n  <h4>Required checkbox</h4>\n  <dxc-checkbox\n    [checked]=\"checked\"\n    label=\"Checkbox\"\n    (onChange)=\"onChange()\"\n    labelPosition=\"after\"\n    [required]=\"true\"\n  ></dxc-checkbox>\n</div>\n\n<div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"small-size-single-line\">\n    <h5>Small size - Label max size single line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Small siz\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"small\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"small-size-multi-line\">\n    <h5>Small size - Label min size multi line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Small size\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"small\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"medium-size-single-line\">\n    <h5>Medium size - Label max size single line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Medium size example lab\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"medium\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"medium-size-multi-line\">\n    <h5>Medium size - Label min size multi line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Medium size example labe\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"medium\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"large-size-single-line\">\n    <h5>Large size - Label max size single line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Large size example label checkbox checkbox checkbox ch\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"large\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"large-size-multi-line\">\n    <h5>Large size - Label min size multi line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Large size example label checkbox checkbox checkbox che\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"large\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size-single-line\">\n    <h5>FillParent size - Label max size single line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"FillParent size example label checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox check\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"fillParent\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size-multi-line\">\n    <h5>FillParent size - Label min size multi line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"FillParent size example label checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkb\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"fillParent\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"fitContent-size-single-line\">\n    <h5>FitContent size - Label max size single line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"FitContent size example label checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox chec\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"fitContent\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"fitContent-size-multi-line\">\n    <h5>FitContent size - Label min size multi line</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"FitContent size example label checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox checkbox check\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      size=\"fitContent\"\n    ></dxc-checkbox>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"xxsmall\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"xsmall\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"small\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"medium\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"large\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"xlarge\"\n    ></dxc-checkbox>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-checkbox\n      [checked]=\"checked\"\n      label=\"Checkbox\"\n      (onChange)=\"onChange()\"\n      labelPosition=\"after\"\n      margin=\"xxlarge\"\n    ></dxc-checkbox>\n  </div> \n</div>";
      /***/
    },

    /***/
    "QzQ5":
    /*!******************************************************!*\
      !*** ./src/app/pages/spinner/spinner.component.scss ***!
      \******************************************************/

    /*! exports provided: default */

    /***/
    function QzQ5(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3NwaW5uZXIvc3Bpbm5lci5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "SA0C":
    /*!********************************************************!*\
      !*** ./src/app/pages/paginator/paginator.component.ts ***!
      \********************************************************/

    /*! exports provided: PaginatorComponent */

    /***/
    function SA0C(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "PaginatorComponent", function () {
        return PaginatorComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_paginator_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./paginator.component.html */
      "btvE");
      /* harmony import */


      var _paginator_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./paginator.component.scss */
      "dsOm");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var PaginatorComponent = /*#__PURE__*/function () {
        function PaginatorComponent() {
          _classCallCheck(this, PaginatorComponent);

          this.paginationActions = ['prev', 'next', 'first'];
          this.page = 1;
          this.totalItems = 27;
          this.itemsPerPage = 5;
          this.options = [10, 20, 30];
        }

        _createClass(PaginatorComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "navigate",
          value: function navigate(page, operation) {
            this.page = page;
            console.log('navigate: ' + operation);
          }
        }, {
          key: "itemsPerPageEvent",
          value: function itemsPerPageEvent($event) {
            this.itemsPerPage = $event;
            this.page = 1;
          }
        }]);

        return PaginatorComponent;
      }();

      PaginatorComponent.ctorParameters = function () {
        return [];
      };

      PaginatorComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-paginator',
        template: _raw_loader_paginator_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_paginator_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], PaginatorComponent);
      /***/
    },

    /***/
    "ShxF":
    /*!*******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/accordion/accordion.component.html ***!
      \*******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function ShxF(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <div className=\"test-case\" id=\"uncontrolled\">\n    <h4>Uncontrolled Accordion</h4>\n    <dxc-accordion\n      label=\"Accordion\"\n      (onClick)=\"uncontrolledIsExpanded($event)\"\n    >\n      <dxc-accordion-icon>\n        <svg\n          version=\"1.1\"\n          xmlns=\"http://www.w3.org/2000/svg\"\n          xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n          x=\"0px\"\n          y=\"0px\"\n          width=\"24px\"\n          height=\"24px\"\n          viewBox=\"0 0 24 24\"\n          enable-background=\"new 0 0 24 24\"\n          xml:space=\"preserve\"\n        >\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-accordion-icon>\n      <dxc-accordion label=\"Label 1\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion>\n  </div>\n  <div className=\"test-case\" id=\"light-theme-default\">\n    <h4>Default Accordion</h4>\n    <dxc-accordion\n      label=\"Accordion\"\n      [isExpanded]=\"isExpanded\"\n      (onClick)=\"changeIsExpanded($event)\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit amet blandit leo lobortis eget.\n      </div>\n    </dxc-accordion>\n  </div>\n\n  <div>\n    <div className=\"test-case\" id=\"icon-before-default\">\n      <h4>Icon - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        iconSrc=\"{{ homeLogo }}\"\n        [isExpanded]=\"isExpanded\"\n        (onClick)=\"changeIsExpanded($event)\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"disabled-default\">\n      <h4>Disabled - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        disabled=\"true\"\n        [isExpanded]=\"isExpanded\"\n        (onClick)=\"changeIsExpanded($event)\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"label-max-size\">\n      <h4>Max label size single line - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion label max size example simgle line accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion ac\"\n        (onClick)=\"changeIsExpanded($event)\"\n        [isExpanded]=\"isExpanded\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"label-min-size\">\n      <h4>Min label size multiline - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion label max size example simgle line accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion accordion acc\"\n        (onClick)=\"changeIsExpanded($event)\"\n        [isExpanded]=\"isExpanded\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"assistive-text-default\">\n      <h4>Assistive text - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        assistiveText=\"Assistive text\"\n        (onClick)=\"changeIsExpanded($event)\"\n        [isExpanded]=\"isExpanded\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"assistive-text-max-size\">\n      <h4>Max assistive text size single line - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        assistiveText=\"Assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assi\"\n        (onClick)=\"changeIsExpanded($event)\"\n        [isExpanded]=\"isExpanded\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"assistive-text-min-size\">\n      <h4>Min assistive text size multiline - Default Accordion</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        assistiveText=\"Assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assistive text assis\"\n        (onClick)=\"changeIsExpanded($event)\"\n        [isExpanded]=\"isExpanded\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div>\n      <h4>Margins</h4>\n      <div className=\"test-case\" id=\"xxsmall-margin\">\n        <h5>xxsmall margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"xxsmall\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xsmall-margin\">\n        <h5>xsmall margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"xsmall\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"small-margin\">\n        <h5>Small margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"small\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"medium-margin\">\n        <h5>Medium margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"medium\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"large-margin\">\n        <h5>Large margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"large\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xlarge-margin\">\n        <h5>xlarge margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"xlarge\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xxlarge-margin\">\n        <h5>xxlarge margin</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          margin=\"xxlarge\"\n          (onClick)=\"changeIsExpanded($event)\"\n          [isExpanded]=\"isExpanded\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n    </div>\n\n    <div>\n      <h4>Paddings</h4>\n      <div className=\"test-case\" id=\"xxsmall-padding\">\n        <h5>xxsmall padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"xxsmall\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xsmall-padding\">\n        <h5>xsmall padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"xsmall\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"small-padding\">\n        <h5>Small padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"small\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"medium-padding\">\n        <h5>Medium padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"medium\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"large-padding\">\n        <h5>Large padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"large\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xlarge-padding\">\n        <h5>xlarge padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"xlarge\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n      <div className=\"test-case\" id=\"xxlarge-padding\">\n        <h5>xxlarge padding</h5>\n        <dxc-accordion\n          label=\"Accordion\"\n          [isExpanded]=\"isExpanded\"\n          (onClick)=\"changeIsExpanded($event)\"\n          padding=\"xxlarge\"\n        >\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n            malesuada lacus ex, sit amet blandit leo lobortis eget.\n          </div>\n        </dxc-accordion>\n      </div>\n    </div>\n\n    <div className=\"test-case\" id=\"expanded-max-size-accordion\">\n      <h4>Expanded accordion - Max content size single line</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        [isExpanded]=\"isExpanded\"\n        (onClick)=\"changeIsExpanded($event)\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget lorem ipsum\n          dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada\n          lacu.\n        </div>\n      </dxc-accordion>\n    </div>\n\n    <div className=\"test-case\" id=\"expanded-min-size-accordion\">\n      <h4>Expanded accordion - Min content size multiline</h4>\n      <dxc-accordion\n        label=\"Accordion\"\n        [isExpanded]=\"isExpanded\"\n        (onClick)=\"changeIsExpanded($event)\"\n        padding=\"medium\"\n      >\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget lorem ipsum\n          dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada\n          lacus.\n        </div>\n      </dxc-accordion>\n    </div>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "Sq2H":
    /*!*************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/standard/application-info.component.html ***!
      \*************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function Sq2H(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"application\">\n  <h2>Basic application layout</h2>\n  <dxc-application-layout>\n    <dxc-header> <div id=\"unresponsive\">custom dxc header</div></dxc-header>\n    <dxc-application-layout-header>\n      <div style=\"height: 200px; width: 100%; background: #fabada\">\n        CustomHeader\n      </div>\n    </dxc-application-layout-header>\n    <dxc-application-layout-sidenav padding=\"small\" mode=\"push\">\n      <div class=\"customContent\" style=\"width: 100%\">\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n      </div>\n    </dxc-application-layout-sidenav>\n    <dxc-application-layout-main>\n      <dxc-button\n        mode=\"primary\"\n        margin=\"medium\"\n        label=\"Button\"\n        (onClick)=\"changeShowCode()\"\n      ></dxc-button>\n      <!-- \n      <iframe\n        *ngIf=\"showCode\"\n        src=\"https://codesandbox.io/embed/dxc-technologyhalstack-angularbutton-tr47c?fontsize=14&hidenavigation=1&module=%2Fsrc%2Fapp%2Fapp.component.html&theme=dark\"\n        style=\"\n          width: 100%;\n          height: 500px;\n          border: 0;\n          border-radius: 4px;\n          overflow: hidden;\n        \"\n        title=\"dxc-technology/halstack-angular/button\"\n        allow=\"accelerometer; ambient-light-sensor; camera; encrypted-media; geolocation; gyroscope; hid; microphone; midi; payment; usb; vr; xr-spatial-tracking\"\n        sandbox=\"allow-forms allow-modals allow-popups allow-presentation allow-same-origin allow-scripts\"\n      ></iframe>\n      -->\n      <div class=\"customContent\">\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n        <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>--> <p>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Quisque ac\n          vehicula justo. Aliquam at nunc ac risus blandit dapibus ut eget\n          lectus. Proin et diam eu lacus ornare porta et nec dolor. Morbi eget\n          elementum dui. Nullam convallis laoreet quam, in commodo tortor\n          dignissim nec. Mauris et accumsan est. Nam fringilla tincidunt augue\n          eu molestie. Morbi ornare, eros ac viverra viverra, elit mauris tempor\n          eros, nec finibus risus lorem sit amet elit. Morbi consectetur ante\n          molestie tincidunt dignissim. Vestibulum sed aliquet sem, sed egestas\n          mauris.\n        </p>\n      </div>\n    </dxc-application-layout-main>\n    <dxc-footer\n      copyright=\"© DXC Technology 2019. All rights reserved.\"\n      [bottomLinks]=\"bottom\"\n      [socialLinks]=\"social\"\n    ></dxc-footer>\n    <dxc-application-layout-footer>\n      <div style=\"height: 200px; width: 100%; background: #fabada\">\n        CustomFooter\n      </div>\n    </dxc-application-layout-footer>\n  </dxc-application-layout>\n</div>\n";
      /***/
    },

    /***/
    "Sy1n":
    /*!**********************************!*\
      !*** ./src/app/app.component.ts ***!
      \**********************************/

    /*! exports provided: AppComponent */

    /***/
    function Sy1n(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AppComponent", function () {
        return AppComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_app_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./app.component.html */
      "xYZN");
      /* harmony import */


      var _app_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./app.component.scss */
      "ynWL");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _components__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! ./components */
      "ePd2");
      /* harmony import */


      var _angular_common_http__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! @angular/common/http */
      "vobO");
      /* harmony import */


      var _dxc_ngx_cdk_src_lib_theme_theme_service__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(
      /*! ../../../dxc-ngx-cdk/src/lib/theme/theme.service */
      "Lci4");

      var AppComponent = /*#__PURE__*/function () {
        function AppComponent(http, themeService) {
          _classCallCheck(this, AppComponent);

          this.http = http;
          this.themeService = themeService;
          this.title = 'dxc-angular-cdk';
          this.checked = true;
          this.birthday = new Date(1992, 11, 5);
          this.minDate = new Date(2000, 0, 1);
          this.maxDate = new Date(2020, 0, 1);
          this.components = _components__WEBPACK_IMPORTED_MODULE_4__["Components"];
        }

        _createClass(AppComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {} // Prevent Saturday and Sunday from being selected.

        }, {
          key: "filter",
          value: function filter(d) {
            return d.getDay() !== 0 && d.getDay() !== 6;
          }
        }, {
          key: "isRequired",
          value: function isRequired() {
            return true;
          }
        }]);

        return AppComponent;
      }();

      AppComponent.ctorParameters = function () {
        return [{
          type: _angular_common_http__WEBPACK_IMPORTED_MODULE_5__["HttpClient"]
        }, {
          type: _dxc_ngx_cdk_src_lib_theme_theme_service__WEBPACK_IMPORTED_MODULE_6__["ThemeService"],
          decorators: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_3__["Inject"],
            args: ['ThemeService']
          }]
        }];
      };

      AppComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-root',
        template: _raw_loader_app_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_app_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [_angular_common_http__WEBPACK_IMPORTED_MODULE_5__["HttpClient"], _dxc_ngx_cdk_src_lib_theme_theme_service__WEBPACK_IMPORTED_MODULE_6__["ThemeService"]])], AppComponent);
      /***/
    },

    /***/
    "T1wy":
    /*!***********************************************************!*\
      !*** ./src/app/pages/textarea/textarea-info.component.ts ***!
      \***********************************************************/

    /*! exports provided: TextareaInfoComponent */

    /***/
    function T1wy(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TextareaInfoComponent", function () {
        return TextareaInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_textarea_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./textarea-info.component.html */
      "uM8r");
      /* harmony import */


      var _textarea_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./textarea-info.component.scss */
      "Low4");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var TextareaInfoComponent = /*#__PURE__*/function () {
        function TextareaInfoComponent() {
          _classCallCheck(this, TextareaInfoComponent);
        }

        _createClass(TextareaInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
          /**
          *
          * @param value OnChange function , controlling value. It only changes when new
          * length value is equal or less than 5
          */

        }, {
          key: "onChange",
          value: function onChange(value) {
            if (value.length <= 5) {
              this.inputValue = value;
            }
          }
        }, {
          key: "onBlur",
          value: function onBlur(event) {
            console.log("textarea-default blur event");
          }
        }]);

        return TextareaInfoComponent;
      }();

      TextareaInfoComponent.ctorParameters = function () {
        return [];
      };

      TextareaInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'textarea-info',
        template: _raw_loader_textarea_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_textarea_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TextareaInfoComponent);
      /***/
    },

    /***/
    "UITQ":
    /*!*********************************************************!*\
      !*** ./src/app/pages/dialog/dialog-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function UITQ(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2RpYWxvZy9kaWFsb2ctaW5mby5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "UJMV":
    /*!*********************************************************!*\
      !*** ./src/app/pages/button/button-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function UJMV(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "h2 {\n  padding-left: 10px;\n  padding-top: 10px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvYnV0dG9uL2J1dHRvbi1pbmZvLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUNBO0VBQ0Usa0JBQUE7RUFDRixpQkFBQTtBQUFBIiwiZmlsZSI6InByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvYnV0dG9uL2J1dHRvbi1pbmZvLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiXG5oMiB7XG4gIHBhZGRpbmctbGVmdDogMTBweDtcbnBhZGRpbmctdG9wOiAxMHB4O1xufVxuIl19 */";
      /***/
    },

    /***/
    "URyJ":
    /*!**************************************************!*\
      !*** ./src/app/pages/upload/upload.component.ts ***!
      \**************************************************/

    /*! exports provided: UploadComponent */

    /***/
    function URyJ(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "UploadComponent", function () {
        return UploadComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_upload_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./upload.component.html */
      "VRrN");
      /* harmony import */


      var _upload_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./upload.component.scss */
      "+o70");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var UploadComponent = /*#__PURE__*/function () {
        function UploadComponent() {
          _classCallCheck(this, UploadComponent);
        }

        _createClass(UploadComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "fileUpload",
          value: function fileUpload(file) {
            return Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__awaiter"])(this, void 0, void 0, /*#__PURE__*/regeneratorRuntime.mark(function _callee() {
              var result;
              return regeneratorRuntime.wrap(function _callee$(_context) {
                while (1) {
                  switch (_context.prev = _context.next) {
                    case 0:
                      _context.next = 2;
                      return new Promise(function (resolve) {
                        return setTimeout(resolve, 8000);
                      });

                    case 2:
                      result = _context.sent;
                      return _context.abrupt("return", result);

                    case 4:
                    case "end":
                      return _context.stop();
                  }
                }
              }, _callee);
            }));
          }
        }]);

        return UploadComponent;
      }();

      UploadComponent.ctorParameters = function () {
        return [];
      };

      UploadComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-upload',
        template: _raw_loader_upload_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_upload_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], UploadComponent);
      /***/
    },

    /***/
    "Urs+":
    /*!*******************************************************!*\
      !*** ./src/app/pages/button/button-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: ButtonInfoComponent */

    /***/
    function Urs(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ButtonInfoComponent", function () {
        return ButtonInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_button_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./button-info.component.html */
      "r9Ly");
      /* harmony import */


      var _button_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./button-info.component.scss */
      "UJMV");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ButtonInfoComponent = /*#__PURE__*/function () {
        function ButtonInfoComponent() {
          _classCallCheck(this, ButtonInfoComponent);

          this.margins = {
            top: "medium",
            right: "small",
            bottom: "medium"
          };
          this.mode = "basic";
          this.checked = true;
        }

        _createClass(ButtonInfoComponent, [{
          key: "showAlert",
          value: function showAlert(event) {
            window.alert('Button1');
          }
        }, {
          key: "updateMode",
          value: function updateMode(event) {
            this.mode = event.target.value;
            console.log(this.mode);
          }
        }, {
          key: "changeCheckBoxValue",
          value: function changeCheckBoxValue() {
            this.checked = !this.checked;
          }
        }]);

        return ButtonInfoComponent;
      }();

      ButtonInfoComponent.ctorParameters = function () {
        return [];
      };

      ButtonInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'button-info',
        template: _raw_loader_button_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_button_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ButtonInfoComponent);
      /***/
    },

    /***/
    "VRrN":
    /*!*************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/upload/upload.component.html ***!
      \*************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function VRrN(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<dxc-upload [uploadCallback]=\"fileUpload\"></dxc-upload>";
      /***/
    },

    /***/
    "WAcF":
    /*!********************************************************!*\
      !*** ./src/app/pages/tag-info/tag-info.component.scss ***!
      \********************************************************/

    /*! exports provided: default */

    /***/
    function WAcF(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RhZy1pbmZvL3RhZy1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "WCl4":
    /*!********************************************************************!*\
      !*** ./src/app/pages/resultset-table/resultset-table.component.ts ***!
      \********************************************************************/

    /*! exports provided: ResultsetTableComponent */

    /***/
    function WCl4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ResultsetTableComponent", function () {
        return ResultsetTableComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_resultset_table_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./resultset-table.component.html */
      "FSiv");
      /* harmony import */


      var _resultset_table_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./resultset-table.component.scss */
      "ZMU9");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ResultsetTableComponent = /*#__PURE__*/function () {
        function ResultsetTableComponent() {
          _classCallCheck(this, ResultsetTableComponent);

          this.itemsPerPage = "5";
          this.falseShowGoToPage = false;
          this.options = [10, 20, 30];
          this.data = [{
            user: "user1",
            email: "user1@gmail.com"
          }, {
            user: "pepe",
            email: "user2@gmail.com"
          }, {
            user: "user555",
            email: "user2@gmail.com"
          }, {
            user: "aida",
            email: "user2@gmail.com"
          }, {
            user: "user75",
            email: "user2@gmail.com"
          }, {
            user: "espe",
            email: "user2@gmail.com"
          }, {
            user: "user7",
            email: "user2@gmail.com"
          }, {
            user: "user8",
            email: "user2@gmail.com"
          }, {
            user: "user9",
            email: "user2@gmail.com"
          }, {
            user: "user10",
            email: "user2@gmail.com"
          }, {
            user: "user177",
            email: "user2@gmail.com"
          }, {
            user: "user125",
            email: "user2@gmail.com"
          }, {
            user: "user13456",
            email: "user2@gmail.com"
          }, {
            user: "user14",
            email: "user2@gmail.com"
          }, {
            user: "user16",
            email: "user2@gmail.com"
          }, {
            user: "user30",
            email: "user2@gmail.com"
          }, {
            user: "user167",
            email: "user2@gmail.com"
          }];
        }

        _createClass(ResultsetTableComponent, [{
          key: "itemsPerPageEvent",
          value: function itemsPerPageEvent($event) {
            console.log($event);
            this.itemsPerPage = $event;
          }
        }, {
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return ResultsetTableComponent;
      }();

      ResultsetTableComponent.ctorParameters = function () {
        return [];
      };

      ResultsetTableComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'resultset-table-info',
        template: _raw_loader_resultset_table_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_resultset_table_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ResultsetTableComponent);
      /***/
    },

    /***/
    "WoHz":
    /*!*****************************************************************!*\
      !*** ../dxc-ngx-cdk/src/lib/dxc-upload/dxc-upload.component.ts ***!
      \*****************************************************************/

    /*! exports provided: DxcUploadComponent */

    /***/
    function WoHz(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "DxcUploadComponent", function () {
        return DxcUploadComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_dxc_upload_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./dxc-upload.component.html */
      "0xp1");
      /* harmony import */


      var _dxc_upload_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./dxc-upload.component.scss */
      "bmpZ");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _utils__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! ../utils */
      "/oUU");
      /* harmony import */


      var emotion__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! emotion */
      "qzvP");
      /* harmony import */


      var rxjs__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(
      /*! rxjs */
      "+kfY");
      /* harmony import */


      var _angular_cdk_coercion__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(
      /*! @angular/cdk/coercion */
      "5XID");

      var DxcUploadComponent = /*#__PURE__*/function () {
        function DxcUploadComponent(utils) {
          _classCallCheck(this, DxcUploadComponent);

          this.utils = utils;
          this.files = [];
          this.uploadedFiles = [];
          this.newFile = new _angular_core__WEBPACK_IMPORTED_MODULE_3__["EventEmitter"]();
          this.defaultInputs = new rxjs__WEBPACK_IMPORTED_MODULE_6__["BehaviorSubject"]({
            margin: null,
            tabIndexValue: 0
          });
        }

        _createClass(DxcUploadComponent, [{
          key: "tabIndexValue",
          get: function get() {
            return this._tabIndexValue;
          },
          set: function set(value) {
            this._tabIndexValue = Object(_angular_cdk_coercion__WEBPACK_IMPORTED_MODULE_7__["coerceNumberProperty"])(value);
          }
        }, {
          key: "ngOnInit",
          value: function ngOnInit() {
            this.className = "".concat(this.setDxcUploadDynamicStyle(this.defaultInputs.getValue()));
          }
        }, {
          key: "ngOnChanges",
          value: function ngOnChanges(changes) {
            var inputs = Object.keys(changes).reduce(function (result, item) {
              result[item] = changes[item].currentValue;
              return result;
            }, {});
            this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
            this.className = "".concat(this.setDxcUploadDynamicStyle(this.defaultInputs.getValue()));
          }
        }, {
          key: "addFiles",
          value: function addFiles($event) {
            var _this = this;

            var aux = this;
            Array.from($event).forEach(function (file) {
              _this.getPreview(file);
            });
          }
        }, {
          key: "getPreview",
          value: function getPreview(file) {
            var _this2 = this;

            var reader = new FileReader();
            reader.readAsDataURL(file);

            reader.onload = function (event) {
              if (!file.type.includes("image") || file.type.includes("image/svg")) {
                var fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = null;

                _this2.files.push(fileToPush);
              } else {
                var _fileToPush = {};
                _fileToPush["status"] = "pending";
                _fileToPush["fileData"] = file;
                _fileToPush["image"] = event.target["result"];

                _this2.files.push(_fileToPush);
              }
            };
          }
        }, {
          key: "getFilesToUpload",
          value: function getFilesToUpload() {
            var aux = this;
            return this.files.filter(function (file) {
              return file.status === "pending";
            }).map(function (file) {
              var fileInfo = {};
              fileInfo["name"] = file.fileData.name;
              fileInfo["format"] = file.fileData.type;
              fileInfo["image"] = file.image;

              fileInfo["removeFile"] = function () {
                var index = aux.files.indexOf(file, 0);

                if (index > -1) {
                  aux.files.splice(index, 1);
                }
              };

              return fileInfo;
            });
          }
        }, {
          key: "getUploadedFiles",
          value: function getUploadedFiles() {
            var aux = this;
            this.uploadedFiles = this.files.filter(function (file) {
              return file.status !== "pending";
            }).map(function (file) {
              var fileInfo = {};
              fileInfo["name"] = file.fileData.name;
              fileInfo["format"] = file.fileData.type;
              fileInfo["status"] = file.status;
              fileInfo["errorMessage"] = file.errorMessage;
              return fileInfo;
            });
          }
        }, {
          key: "getSuccessfullyUploadedFiles",
          value: function getSuccessfullyUploadedFiles() {
            return this.files.filter(function (file) {
              return file.status === "success";
            }).length;
          }
        }, {
          key: "toUploadVisibility",
          value: function toUploadVisibility() {
            var pending = this.files.filter(function (file) {
              return file.status === "pending";
            });

            if (pending.length === 0) {
              return true;
            } else {
              return false;
            }
          }
        }, {
          key: "uploadedVisibility",
          value: function uploadedVisibility() {
            var pending = this.files.filter(function (file) {
              return file.status !== "pending";
            });

            if (pending.length === 0) {
              return false;
            } else {
              return true;
            }
          }
        }, {
          key: "handleUpload",
          value: function handleUpload() {
            var _this3 = this;

            var aux = this;
            this.files.forEach(function (file) {
              if (file.status === "pending") {
                file.status = "processing";

                _this3.uploadCallback(file).then(function () {
                  file.status = "success";
                  aux.getUploadedFiles();
                })["catch"](function (err) {
                  file.status = "error";
                  file.errorMessage = err;
                  aux.getUploadedFiles();
                })["finally"]();

                _this3.getUploadedFiles();
              }
            });
          }
        }, {
          key: "setDxcUploadDynamicStyle",
          value: function setDxcUploadDynamicStyle(input) {
            return emotion__WEBPACK_IMPORTED_MODULE_5__["css"](_templateObject23 || (_templateObject23 = _taggedTemplateLiteral(["\n      ", ";\n    "])), this.utils.getMargins(input.margin));
          }
        }]);

        return DxcUploadComponent;
      }();

      DxcUploadComponent.ctorParameters = function () {
        return [{
          type: _utils__WEBPACK_IMPORTED_MODULE_4__["CssUtils"]
        }];
      };

      DxcUploadComponent.propDecorators = {
        uploadCallback: [{
          type: _angular_core__WEBPACK_IMPORTED_MODULE_3__["Input"]
        }],
        margin: [{
          type: _angular_core__WEBPACK_IMPORTED_MODULE_3__["Input"]
        }],
        tabIndexValue: [{
          type: _angular_core__WEBPACK_IMPORTED_MODULE_3__["Input"]
        }],
        className: [{
          type: _angular_core__WEBPACK_IMPORTED_MODULE_3__["HostBinding"],
          args: ["class"]
        }]
      };
      DxcUploadComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "dxc-upload",
        template: _raw_loader_dxc_upload_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        providers: [_utils__WEBPACK_IMPORTED_MODULE_4__["CssUtils"]],
        styles: [_dxc_upload_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [_utils__WEBPACK_IMPORTED_MODULE_4__["CssUtils"]])], DxcUploadComponent);
      /***/
    },

    /***/
    "Wydo":
    /*!***************************************************!*\
      !*** ./src/app/pages/tabs/tabs-info.component.ts ***!
      \***************************************************/

    /*! exports provided: TabsInfoComponent */

    /***/
    function Wydo(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TabsInfoComponent", function () {
        return TabsInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_tabs_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./tabs-info.component.html */
      "GQjD");
      /* harmony import */


      var _tabs_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./tabs-info.component.scss */
      "n4Yj");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var TabsInfoComponent = /*#__PURE__*/function () {
        function TabsInfoComponent() {
          _classCallCheck(this, TabsInfoComponent);

          this.tabId = 2;
        }

        _createClass(TabsInfoComponent, [{
          key: "tabClicked",
          value: function tabClicked(tabId) {
            this.tabId = tabId;
            console.log("Tab clicked " + tabId);
          }
        }, {
          key: "uncontrolledTabClicked",
          value: function uncontrolledTabClicked(tabId) {
            console.log("Uncontrolled Tab clicked " + tabId);
          }
        }, {
          key: "hover",
          value: function hover() {
            console.log("Hover in tab");
          }
        }]);

        return TabsInfoComponent;
      }();

      TabsInfoComponent.ctorParameters = function () {
        return [];
      };

      TabsInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "tabs-info",
        template: _raw_loader_tabs_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_tabs_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TabsInfoComponent);
      /***/
    },

    /***/
    "XFc7":
    /*!*************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/wizard/wizard.component.html ***!
      \*************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function XFc7(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <h3>Default wizard</h3>\n  <dxc-wizard (onStepClick)=\"myOnStepClick2($event)\">\n    <dxc-wizard-step></dxc-wizard-step>\n    <dxc-wizard-step></dxc-wizard-step>\n    <dxc-wizard-step disabled=\"true\"></dxc-wizard-step>\n    <dxc-wizard-step valid=\"false\"></dxc-wizard-step>\n  </dxc-wizard>\n</div>\n<div>\n  <h3>Controlled wizard</h3>\n  <dxc-wizard\n    [currentStep]=\"currentStep2\"\n    (onStepClick)=\"myOnStepClick2($event)\"\n  >\n    <dxc-wizard-step></dxc-wizard-step>\n    <dxc-wizard-step></dxc-wizard-step>\n    <dxc-wizard-step></dxc-wizard-step>\n    <dxc-wizard-step valid=\"false\"></dxc-wizard-step>\n  </dxc-wizard>\n  <dxc-wizard [currentStep]=\"currentStep\" (onStepClick)=\"myOnStepClick($event)\">\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <svg viewBox=\"0 0 24 24\" fill=\"currentColor\">\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n          <path\n            d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n          />\n        </svg>\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <svg viewBox=\"0 0 24 24\" fill=\"currentColor\">\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n          <path\n            d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n          />\n        </svg>\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <img src=\"./assets/images/home.svg\" />\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <img src=\"./assets/images/home.svg\" />\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n  </dxc-wizard>\n</div>\n<div>\n  <h3>Vertical wizards</h3>\n  <dxc-wizard mode=\"vertical\">\n    <dxc-wizard-step\n      label=\"First step\"\n      description=\"My step description\"\n      valid=\"false\"\n    ></dxc-wizard-step>\n    <dxc-wizard-step\n      label=\"Second step\"\n      description=\"Another step description\"\n      valid=\"true\"\n    ></dxc-wizard-step>\n    <dxc-wizard-step\n      label=\"Third step\"\n      description=\"Almost finished\"\n    ></dxc-wizard-step>\n    <dxc-wizard-step\n      label=\"Forth step\"\n      description=\"Disabled step\"\n      disabled=\"true\"\n    >\n      <dxc-wizard-icon>\n        <svg fill=\"currentColor\" viewBox=\"0 0 24 24\">\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n  </dxc-wizard>\n  <dxc-wizard mode=\"vertical\">\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <svg fill=\"currentColor\" viewBox=\"0 0 24 24\">\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <svg fill=\"currentColor\" viewBox=\"0 0 24 24\">\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <img src=\"./assets/images/home.svg\" />\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n    <dxc-wizard-step>\n      <dxc-wizard-icon>\n        <img src=\"./assets/images/home.svg\" />\n      </dxc-wizard-icon>\n    </dxc-wizard-step>\n  </dxc-wizard>\n</div>\n";
      /***/
    },

    /***/
    "XMEc":
    /*!***********************************************************!*\
      !*** ./src/app/pages/heading/heading-info.component.scss ***!
      \***********************************************************/

    /*! exports provided: default */

    /***/
    function XMEc(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2hlYWRpbmcvaGVhZGluZy1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "XiRL":
    /*!****************************************************!*\
      !*** ./src/app/pages/wizard/wizard.component.scss ***!
      \****************************************************/

    /*! exports provided: default */

    /***/
    function XiRL(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3dpemFyZC93aXphcmQuY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "ZAI4":
    /*!*******************************!*\
      !*** ./src/app/app.module.ts ***!
      \*******************************/

    /*! exports provided: AppModule */

    /***/
    function ZAI4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AppModule", function () {
        return AppModule;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _app_routing_module__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./app-routing.module */
      "vY5A");
      /* harmony import */


      var _app_component__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! ./app.component */
      "Sy1n");
      /* harmony import */


      var _pages_button_button_info_component__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! ./pages/button/button-info.component */
      "Urs+");
      /* harmony import */


      var _pages_slider_slider_info_component__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! ./pages/slider/slider-info.component */
      "/Ta7");
      /* harmony import */


      var _pages_checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(
      /*! ./pages/checkbox/checkbox-info.component */
      "axX4");
      /* harmony import */


      var _pages_date_date_info_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(
      /*! ./pages/date/date-info.component */
      "k81G");
      /* harmony import */


      var _pages_dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(
      /*! ./pages/dialog/dialog-info.component */
      "uaw7");
      /* harmony import */


      var _pages_header_header_info_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(
      /*! ./pages/header/header-info.component */
      "KWYI");
      /* harmony import */


      var _pages_inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(
      /*! ./pages/inputText/text-input-info.component */
      "e9hV");
      /* harmony import */


      var _pages_select_select_info_component__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(
      /*! ./pages/select/select-info.component */
      "6GPg");
      /* harmony import */


      var _pages_spinner_spinner_component__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(
      /*! ./pages/spinner/spinner.component */
      "8LE0");
      /* harmony import */


      var _pages_switch_switch_info_component__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(
      /*! ./pages/switch/switch-info.component */
      "hrMF");
      /* harmony import */


      var _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(
      /*! @angular/platform-browser/animations */
      "5lCh");
      /* harmony import */


      var _pages_radio_radio_info_component__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(
      /*! ./pages/radio/radio-info.component */
      "kLFc");
      /* harmony import */


      var _pages_dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_16__ = __webpack_require__(
      /*! ./pages/dropdown/dropdown-info.component */
      "AoQK");
      /* harmony import */


      var _pages_footer_footer_info_component__WEBPACK_IMPORTED_MODULE_17__ = __webpack_require__(
      /*! ./pages/footer/footer-info.component */
      "Lu30");
      /* harmony import */


      var _pages_accordion_accordion_component__WEBPACK_IMPORTED_MODULE_18__ = __webpack_require__(
      /*! ./pages/accordion/accordion.component */
      "GMrD");
      /* harmony import */


      var _pages_alert_alert_component__WEBPACK_IMPORTED_MODULE_19__ = __webpack_require__(
      /*! ./pages/alert/alert.component */
      "0081");
      /* harmony import */


      var _pages_box_box_component__WEBPACK_IMPORTED_MODULE_20__ = __webpack_require__(
      /*! ./pages/box/box.component */
      "rOP9");
      /* harmony import */


      var _angular_common_http__WEBPACK_IMPORTED_MODULE_21__ = __webpack_require__(
      /*! @angular/common/http */
      "vobO");
      /* harmony import */


      var _pages_all_all_component__WEBPACK_IMPORTED_MODULE_22__ = __webpack_require__(
      /*! ./pages/all/all.component */
      "AGRn");
      /* harmony import */


      var _pages_table_table_info_component__WEBPACK_IMPORTED_MODULE_23__ = __webpack_require__(
      /*! ./pages/table/table-info.component */
      "5cYm");
      /* harmony import */


      var _pages_card_card_info_component__WEBPACK_IMPORTED_MODULE_24__ = __webpack_require__(
      /*! ./pages/card/card-info.component */
      "Kd+h");
      /* harmony import */


      var _pages_tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_25__ = __webpack_require__(
      /*! ./pages/tag-info/tag-info.component */
      "bcK3");
      /* harmony import */


      var _pages_progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_26__ = __webpack_require__(
      /*! ./pages/progressBar/progressBar-info.component */
      "ra27");
      /* harmony import */


      var _pages_tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_27__ = __webpack_require__(
      /*! ./pages/tabbed-section/tabbed-section.component */
      "9cCC");
      /* harmony import */


      var _pages_tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_28__ = __webpack_require__(
      /*! ./pages/tabs/tabs-info.component */
      "Wydo");
      /* harmony import */


      var _pages_paginator_paginator_component__WEBPACK_IMPORTED_MODULE_29__ = __webpack_require__(
      /*! ./pages/paginator/paginator.component */
      "SA0C");
      /* harmony import */


      var _pages_link_link_info_component__WEBPACK_IMPORTED_MODULE_30__ = __webpack_require__(
      /*! ./pages/link/link-info.component */
      "Q9UC");
      /* harmony import */


      var _pages_sidenav_sidenav_info_component__WEBPACK_IMPORTED_MODULE_31__ = __webpack_require__(
      /*! ./pages/sidenav/sidenav-info.component */
      "PCsL");
      /* harmony import */


      var _pages_wizard_wizard_component__WEBPACK_IMPORTED_MODULE_32__ = __webpack_require__(
      /*! ./pages/wizard/wizard.component */
      "Hq3K");
      /* harmony import */


      var _pages_heading_heading_info_component__WEBPACK_IMPORTED_MODULE_33__ = __webpack_require__(
      /*! ./pages/heading/heading-info.component */
      "vFgz");
      /* harmony import */


      var _pages_resultset_table_resultset_table_component__WEBPACK_IMPORTED_MODULE_34__ = __webpack_require__(
      /*! ./pages/resultset-table/resultset-table.component */
      "WCl4");
      /* harmony import */


      var _pages_accordion_group_accordion_group_component__WEBPACK_IMPORTED_MODULE_35__ = __webpack_require__(
      /*! ./pages/accordion-group/accordion-group.component */
      "9XYi");
      /* harmony import */


      var _angular_common__WEBPACK_IMPORTED_MODULE_36__ = __webpack_require__(
      /*! @angular/common */
      "2kYt");
      /* harmony import */


      var _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__ = __webpack_require__(
      /*! @dxc-technology/halstack-angular */
      "Udiw");
      /* harmony import */


      var _pages_upload_upload_component__WEBPACK_IMPORTED_MODULE_38__ = __webpack_require__(
      /*! ./pages/upload/upload.component */
      "URyJ");
      /* harmony import */


      var _pages_textarea_textarea_info_component__WEBPACK_IMPORTED_MODULE_39__ = __webpack_require__(
      /*! ./pages/textarea/textarea-info.component */
      "T1wy");
      /* harmony import */


      var _pages_standard_application_info_component__WEBPACK_IMPORTED_MODULE_40__ = __webpack_require__(
      /*! ./pages/standard/application-info.component */
      "d0wp");
      /* harmony import */


      var _pages_chip_chip_component__WEBPACK_IMPORTED_MODULE_41__ = __webpack_require__(
      /*! ./pages/chip/chip.component */
      "obcT");
      /* harmony import */


      var _pages_toggle_group_toggle_group_info_component__WEBPACK_IMPORTED_MODULE_42__ = __webpack_require__(
      /*! ./pages/toggle-group/toggle-group-info.component */
      "aVTN");

      var AppModule = function AppModule() {
        _classCallCheck(this, AppModule);
      };

      AppModule = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_1__["NgModule"])({
        declarations: [_app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"], _pages_button_button_info_component__WEBPACK_IMPORTED_MODULE_4__["ButtonInfoComponent"], _pages_slider_slider_info_component__WEBPACK_IMPORTED_MODULE_5__["SliderInfoComponent"], _pages_card_card_info_component__WEBPACK_IMPORTED_MODULE_24__["CardInfoComponent"], _pages_checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_6__["CheckboxInfoComponent"], _pages_date_date_info_component__WEBPACK_IMPORTED_MODULE_7__["DateInfoComponent"], _pages_dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_8__["DialogInfoComponent"], _pages_header_header_info_component__WEBPACK_IMPORTED_MODULE_9__["HeaderInfoComponent"], _pages_radio_radio_info_component__WEBPACK_IMPORTED_MODULE_15__["RadioInfoComponent"], _pages_accordion_accordion_component__WEBPACK_IMPORTED_MODULE_18__["AccordionComponent"], _pages_alert_alert_component__WEBPACK_IMPORTED_MODULE_19__["AlertComponent"], _pages_box_box_component__WEBPACK_IMPORTED_MODULE_20__["BoxComponent"], _pages_dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_16__["DropdownInfoComponent"], _pages_footer_footer_info_component__WEBPACK_IMPORTED_MODULE_17__["FooterInfoComponent"], _pages_inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_10__["TextInputInfoComponent"], _pages_textarea_textarea_info_component__WEBPACK_IMPORTED_MODULE_39__["TextareaInfoComponent"], _pages_select_select_info_component__WEBPACK_IMPORTED_MODULE_11__["SelectInfoComponent"], _pages_sidenav_sidenav_info_component__WEBPACK_IMPORTED_MODULE_31__["SidenavInfoComponent"], _pages_spinner_spinner_component__WEBPACK_IMPORTED_MODULE_12__["SpinnerInfoComponent"], _pages_switch_switch_info_component__WEBPACK_IMPORTED_MODULE_13__["SwitchInfoComponent"], _pages_table_table_info_component__WEBPACK_IMPORTED_MODULE_23__["TableInfoComponent"], _pages_toggle_group_toggle_group_info_component__WEBPACK_IMPORTED_MODULE_42__["ToggleGroupInfoComponent"], _pages_all_all_component__WEBPACK_IMPORTED_MODULE_22__["AllComponent"], _pages_tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_25__["TagInfoComponent"], _pages_progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_26__["ProgressInfoComponent"], _pages_tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_27__["TabbedSectionComponent"], _pages_tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_28__["TabsInfoComponent"], _pages_paginator_paginator_component__WEBPACK_IMPORTED_MODULE_29__["PaginatorComponent"], _pages_wizard_wizard_component__WEBPACK_IMPORTED_MODULE_32__["WizardComponent"], _pages_link_link_info_component__WEBPACK_IMPORTED_MODULE_30__["LinkInfoComponent"], _pages_heading_heading_info_component__WEBPACK_IMPORTED_MODULE_33__["HeadingInfoComponent"], _pages_resultset_table_resultset_table_component__WEBPACK_IMPORTED_MODULE_34__["ResultsetTableComponent"], _pages_upload_upload_component__WEBPACK_IMPORTED_MODULE_38__["UploadComponent"], _pages_standard_application_info_component__WEBPACK_IMPORTED_MODULE_40__["ApplicationInfoComponent"], _pages_chip_chip_component__WEBPACK_IMPORTED_MODULE_41__["ChipComponent"], _pages_accordion_group_accordion_group_component__WEBPACK_IMPORTED_MODULE_35__["AccordionGroupComponent"]],
        imports: [_app_routing_module__WEBPACK_IMPORTED_MODULE_2__["AppRoutingModule"], _angular_common__WEBPACK_IMPORTED_MODULE_36__["CommonModule"], _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_14__["BrowserAnimationsModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcAccordionModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcAlertModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcBoxModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcButtonModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcCardModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcCheckboxModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcDialogModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcDropdownModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcFooterModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcHeaderModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcInputTextModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcProgressbarModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcSelectModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcSideNavModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcSpinnerModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcSwitchModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcTabsModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcUploadModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcTableModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcDateModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcTagModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcRadioModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcSliderModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcTabbedSectionModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcPaginatorModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcWizardModule"], _angular_common_http__WEBPACK_IMPORTED_MODULE_21__["HttpClientModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcLinkModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcHeadingModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcResultsetTableModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcTextareaModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcToggleGroupModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["ThemeModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcApplicationLayoutModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcChipModule"], _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["DxcAccordionGroupModule"]],
        providers: [{
          provide: "ThemeService",
          useClass: _dxc_technology_halstack_angular__WEBPACK_IMPORTED_MODULE_37__["ThemeService"]
        }],
        bootstrap: [_app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"]]
      })], AppModule);
      /***/
    },

    /***/
    "ZKC9":
    /*!**************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/card/card-info.component.html ***!
      \**************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function ZKC9(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"img-test-case\" id=\"imageCover\">\n  <h4>Image Background Cover</h4>\n  <dxc-card imageSrc=\"{{ iceCream }}\" [imageCover]=\"imageCover\"></dxc-card>\n</div>\n<div className=\"img-test-case\" id=\"imagePosition-after\">\n  <h4>Image Position After</h4>\n  <dxc-card imageSrc=\"{{ iceCream }}\" [imageCover]=\"imageCover\" imagePosition=\"after\">\n  </dxc-card>\n</div>\n<div className=\"img-test-case\" id=\"content-overflow\">\n  <h4>Content Overflow</h4>\n  <dxc-card imageSrc=\"{{ iceCream }}\" [imageCover]=\"imageCover\">\n    Loremipsumdolorsitametconsecteturadipiscingelitseddoeiusmodtemporincididunt\n    ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud\n    exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis\n    aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu\n    fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt\n    in culpa qui officia deserunt mollit anim id est laborum\n  </dxc-card>\n</div>\n\n<h4>Themes</h4>\n<div className=\"img-test-case\" id=\"light-theme\">\n  <h4>Light theme</h4>\n  <dxc-card theme=\"light\" imageSrc=\"{{ iceCream }}\" [imageCover]=\"imageCover\">\n    Lorem Ipsum\n  </dxc-card>\n</div>\n<div className=\"img-test-case\" id=\"medium-theme\">\n  <h4>Medium theme</h4>\n  <dxc-card theme=\"medium\" imageSrc=\"{{ iceCream }}\" [imageCover]=\"imageCover\">\n    Lorem Ipsum\n  </dxc-card>\n</div>\n\n<div className=\"test-case\" id=\"imageBgColor\">\n  <h4>Image Background Color</h4>\n  <dxc-card\n    imageBgColor=\"#6B4187\"\n    imageSrc=\"{{ twitterIcon }}\"\n    imagePadding=\"xxlarge\"\n  ></dxc-card>\n</div>\n<h4>Image Paddings</h4>\n<div className=\"test-case\" id=\"xxsmall-imagePadding\">\n  <h4>xxsmall imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"xxsmall\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xsmall-imagePadding\">\n  <h4>xsmall imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"xsmall\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"small-imagePadding\">\n  <h4>small imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"small\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"medium-imagePadding\">\n  <h4>medium imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"medium\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"large-imagePadding\">\n  <h4>large imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"large\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xlarge-imagePadding\">\n  <h4>xlarge imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"xlarge\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xxlarge-imagePadding\">\n  <h4>xxlarge imagePadding</h4>\n  <dxc-card imageSrc=\"{{ twitterIcon }}\" imagePadding=\"xxlarge\"></dxc-card>\n</div>\n\n<h4>Margins</h4>\n<div className=\"test-case\" id=\"xxsmall-margin\">\n  <h4>xxsmall margin</h4>\n  <dxc-card margin=\"xxsmall\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xsmall-margin\">\n  <h4>xsmall margin</h4>\n  <dxc-card margin=\"xsmall\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"small-margin\">\n  <h4>small margin</h4>\n  <dxc-card margin=\"small\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"medium-margin\">\n  <h4>medium margin</h4>\n  <dxc-card margin=\"medium\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"large-margin\">\n  <h4>large margin</h4>\n  <dxc-card margin=\"large\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xlarge-margin\">\n  <h4>xlarge margin</h4>\n  <dxc-card margin=\"xlarge\"></dxc-card>\n</div>\n<div className=\"test-case\" id=\"xxlarge-margin\">\n  <h4>xxlarge margin</h4>\n  <dxc-card margin=\"xxlarge\"></dxc-card>\n</div>\n";
      /***/
    },

    /***/
    "ZMU9":
    /*!**********************************************************************!*\
      !*** ./src/app/pages/resultset-table/resultset-table.component.scss ***!
      \**********************************************************************/

    /*! exports provided: default */

    /***/
    function ZMU9(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3Jlc3VsdHNldC10YWJsZS9yZXN1bHRzZXQtdGFibGUuY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "aA4D":
    /*!*********************************************************!*\
      !*** ./src/app/pages/switch/switch-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function aA4D(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3N3aXRjaC9zd2l0Y2gtaW5mby5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "aVTN":
    /*!*******************************************************************!*\
      !*** ./src/app/pages/toggle-group/toggle-group-info.component.ts ***!
      \*******************************************************************/

    /*! exports provided: ToggleGroupInfoComponent */

    /***/
    function aVTN(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ToggleGroupInfoComponent", function () {
        return ToggleGroupInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_toggle_group_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./toggle-group-info.component.html */
      "tkVh");
      /* harmony import */


      var _toggle_group_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./toggle-group-info.component.scss */
      "qz8f");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ToggleGroupInfoComponent = /*#__PURE__*/function () {
        function ToggleGroupInfoComponent() {
          _classCallCheck(this, ToggleGroupInfoComponent);

          this.values = ["1", "2"];
        }

        _createClass(ToggleGroupInfoComponent, [{
          key: "selectedNew",
          value: function selectedNew($event) {
            console.log($event);
          }
        }]);

        return ToggleGroupInfoComponent;
      }();

      ToggleGroupInfoComponent.ctorParameters = function () {
        return [];
      };

      ToggleGroupInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "toggle-group-info",
        template: _raw_loader_toggle_group_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_toggle_group_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ToggleGroupInfoComponent);
      /***/
    },

    /***/
    "axX4":
    /*!***********************************************************!*\
      !*** ./src/app/pages/checkbox/checkbox-info.component.ts ***!
      \***********************************************************/

    /*! exports provided: CheckboxInfoComponent */

    /***/
    function axX4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "CheckboxInfoComponent", function () {
        return CheckboxInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_checkbox_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./checkbox-info.component.html */
      "QgsV");
      /* harmony import */


      var _checkbox_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./checkbox-info.component.scss */
      "3f5U");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var CheckboxInfoComponent = /*#__PURE__*/function () {
        function CheckboxInfoComponent() {
          _classCallCheck(this, CheckboxInfoComponent);

          this.checked = false;
        }

        _createClass(CheckboxInfoComponent, [{
          key: "onChange",
          value: function onChange(value) {
            this.checked = value;
            console.debug(value);
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(value) {
            console.debug("uncontrolled change: " + value);
          }
        }]);

        return CheckboxInfoComponent;
      }();

      CheckboxInfoComponent.ctorParameters = function () {
        return [];
      };

      CheckboxInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'checkbox-info',
        template: _raw_loader_checkbox_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_checkbox_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], CheckboxInfoComponent);
      /***/
    },

    /***/
    "b9AY":
    /*!***********************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/alert/alert.component.html ***!
      \***********************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function b9AY(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <h4>Mode</h4>\n  <div className=\"test-case\" id=\"inline-alert\">\n    <h5>Inline alert</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"info\"\n      size=\"small\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"modal-alert\">\n    <h5>Modal alert</h5>\n    <div>\n      <dxc-button\n        mode=\"inline\"\n        theme=\"light\"\n        label=\"Modal Alert\"\n        (onClick)=\"handleVisibility()\"\n        margin=\"medium\"\n      ></dxc-button>\n    </div>\n    <div *ngIf=\"isVisible\">\n      <dxc-alert\n        type=\"info\"\n        mode=\"modal\"\n        (onClose)=\"handleVisibility()\"\n        inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit leo lobortis eget.\"\n        margin=\"medium\"\n      ></dxc-alert>\n    </div>\n  </div>\n</div>\n\n<div>\n  <h4>Types</h4>\n  <div className=\"test-case\" id=\"info-type\">\n    <h5>Info</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"info\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"confirm-type\">\n    <h5>Confirm</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"confirm\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"warning-type\">\n    <h5>Warning</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"warning\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"error-type\">\n    <h5>Error</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"error\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n</div>\n\n<div className=\"test-case\" id=\"max-label-size-single-line\">\n  <h4>Max label size single line</h4>\n  <dxc-alert\n    margin=\"xxsmall\"\n    type=\"info\"\n    inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobo.\"\n  ></dxc-alert>\n</div>\n\n<div className=\"test-case\" id=\"min-label-size-ellipsis\">\n  <h4>Min label size ellipsis</h4>\n  <dxc-alert\n    margin=\"xxsmall\"\n    type=\"info\"\n    inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobor.\"\n  ></dxc-alert>\n</div>\n\n<div>\n  <h4>Closable inline alert</h4>\n  <div className=\"test-case\" id=\"closable-alert\">\n    <dxc-alert\n      margin=\"xxsmall\"\n      type=\"confirm\"\n      mode=\"inline\"\n      (onClose)=\"handleVisibility()\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n</div>\n\n<div>\n  <h4>With children</h4>\n  <div className=\"test-case\" id=\"children-alert\">\n    <dxc-alert\n      type=\"warning\"\n      mode=\"inline\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit leo lobortis eget.\"\n      margin=\"xxsmall\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit amet blandit leo lobortis eget.\n      </div>\n    </dxc-alert>\n  </div>\n</div>\n\n<div>\n  <h4>With children - Max label size</h4>\n  <div className=\"test-case\" id=\"max-label-size-children\">\n    <dxc-alert\n      type=\"warning\"\n      mode=\"inline\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuad.\"\n      margin=\"xxsmall\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit a.\n      </div>\n    </dxc-alert>\n  </div>\n</div>\n\n<div>\n  <h4>With children - Min label size ellipsis</h4>\n  <div className=\"test-case\" id=\"min-label-size-ellipsis-children\">\n    <dxc-alert\n      type=\"warning\"\n      mode=\"inline\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada.\"\n      margin=\"xxsmall\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit am.\n      </div>\n    </dxc-alert>\n  </div>\n</div>\n<div>\n  <h4>With children - Max content size single line</h4>\n  <div className=\"test-case\" id=\"max-content-size-single-line\">\n    <dxc-alert\n      type=\"warning\"\n      mode=\"inline\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit leo lobortis eget.\"\n      margin=\"xxsmall\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit a.\n      </div>\n    </dxc-alert>\n  </div>\n</div>\n\n<div>\n  <h4>With children - Min content size multiline</h4>\n  <div className=\"test-case\" id=\"min-content-size-multiline\">\n    <dxc-alert\n      type=\"warning\"\n      mode=\"inline\"\n      inlineText=\"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit leo lobortis eget.\"\n      margin=\"xxsmall\"\n    >\n      <div>\n        Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n        malesuada lacus ex, sit am.\n      </div>\n    </dxc-alert>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-alert\n      margin=\"xxsmall\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-alert\n      margin=\"xsmall\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-alert\n      margin=\"small\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-alert\n      margin=\"medium\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-alert\n      margin=\"large\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-alert\n      margin=\"xlarge\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-alert\n      margin=\"xxlarge\"\n      inlineText=\" Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse malesuada lacus ex, sit amet blandit\n  leo lobortis eget.\"\n    ></dxc-alert>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "bCtp":
    /*!*******************************************************************!*\
      !*** ./src/app/pages/progressBar/progressBar-info.component.scss ***!
      \*******************************************************************/

    /*! exports provided: default */

    /***/
    function bCtp(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "#dark-theme {\n  background-color: black;\n  color: white;\n  display: flex;\n  flex-direction: column;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvcHJvZ3Jlc3NCYXIvcHJvZ3Jlc3NCYXItaW5mby5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNJLHVCQUFBO0VBQ0EsWUFBQTtFQUNBLGFBQUE7RUFDQSxzQkFBQTtBQUNKIiwiZmlsZSI6InByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvcHJvZ3Jlc3NCYXIvcHJvZ3Jlc3NCYXItaW5mby5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbIiNkYXJrLXRoZW1lIHtcbiAgICBiYWNrZ3JvdW5kLWNvbG9yOiBibGFjaztcbiAgICBjb2xvcjogd2hpdGU7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xufSJdfQ== */";
      /***/
    },

    /***/
    "bcK3":
    /*!******************************************************!*\
      !*** ./src/app/pages/tag-info/tag-info.component.ts ***!
      \******************************************************/

    /*! exports provided: TagInfoComponent */

    /***/
    function bcK3(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TagInfoComponent", function () {
        return TagInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_tag_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./tag-info.component.html */
      "nOH7");
      /* harmony import */


      var _tag_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./tag-info.component.scss */
      "WAcF");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var TagInfoComponent = /*#__PURE__*/function () {
        function TagInfoComponent() {
          _classCallCheck(this, TagInfoComponent);

          this.img = './assets/images/dxclogo.png';
        }

        _createClass(TagInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "onClick",
          value: function onClick() {}
        }]);

        return TagInfoComponent;
      }();

      TagInfoComponent.ctorParameters = function () {
        return [];
      };

      TagInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'app-tag-info',
        template: _raw_loader_tag_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_tag_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TagInfoComponent);
      /***/
    },

    /***/
    "bmpZ":
    /*!*******************************************************************!*\
      !*** ../dxc-ngx-cdk/src/lib/dxc-upload/dxc-upload.component.scss ***!
      \*******************************************************************/

    /*! exports provided: default */

    /***/
    function bmpZ(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = ":host {\n  box-shadow: 0px 3px 6px var(--upload-shadowColor);\n  border-radius: 4px;\n  height: 400px;\n  display: flex;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy9saWIvZHhjLXVwbG9hZC9keGMtdXBsb2FkLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0UsaURBQUE7RUFDQSxrQkFBQTtFQUNBLGFBQUE7RUFDQSxhQUFBO0FBQ0YiLCJmaWxlIjoicHJvamVjdHMvZHhjLW5neC1jZGsvc3JjL2xpYi9keGMtdXBsb2FkL2R4Yy11cGxvYWQuY29tcG9uZW50LnNjc3MiLCJzb3VyY2VzQ29udGVudCI6WyI6aG9zdCB7XG4gIGJveC1zaGFkb3c6IDBweCAzcHggNnB4IHZhcigtLXVwbG9hZC1zaGFkb3dDb2xvcik7XG4gIGJvcmRlci1yYWRpdXM6IDRweDtcbiAgaGVpZ2h0OiA0MDBweDtcbiAgZGlzcGxheTogZmxleDtcbn1cbiJdfQ== */";
      /***/
    },

    /***/
    "btvE":
    /*!*******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/paginator/paginator.component.html ***!
      \*******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function btvE(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n    <h4>Default Paginator</h4>  \n    <dxc-paginator \n        [totalItems]=\"totalItems\"\n        [itemsPerPage]=\"itemsPerPage\"\n        [currentPage]=\"page\"\n        [paginationActions]=\"paginationActions\"\n        [itemsPerPageOptions]=\"options\"\n        goToPage=\"true\"\n        (itemsPerPageFunction)=\"itemsPerPageEvent($event)\"\n        (onGoToPage)=\"navigate($event)\"\n        [showGoToPage]=\"true\"\n        >\n    </dxc-paginator>\n</div>";
      /***/
    },

    /***/
    "d0wp":
    /*!**************************************************************!*\
      !*** ./src/app/pages/standard/application-info.component.ts ***!
      \**************************************************************/

    /*! exports provided: ApplicationInfoComponent */

    /***/
    function d0wp(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ApplicationInfoComponent", function () {
        return ApplicationInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_application_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./application-info.component.html */
      "Sq2H");
      /* harmony import */


      var _application_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./application-info.component.scss */
      "Pm4L");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ApplicationInfoComponent = /*#__PURE__*/function () {
        function ApplicationInfoComponent() {
          _classCallCheck(this, ApplicationInfoComponent);

          this.showCode = false;
          this.social = [{
            href: "https://www.linkedin.com/company/dxctechnology",
            logoSrc: "./assets/images/linkedin.svg"
          }, {
            href: "https://twitter.com/dxctechnology",
            logoSrc: "./assets/images/twitter.svg"
          }, {
            href: "https://www.facebook.com/DXCTechnology/",
            logoSrc: "./assets/images/facebook.svg"
          }];
          this.bottom = [{
            href: "https://www.linkedin.com/company/dxctechnology",
            text: "Linkedin"
          }, {
            href: "https://twitter.com/dxctechnology",
            text: "Twitter"
          }, {
            href: "https://www.facebook.com/DXCTechnology/",
            text: "Facebook"
          }];
        }

        _createClass(ApplicationInfoComponent, [{
          key: "changeShowCode",
          value: function changeShowCode() {
            this.showCode = !this.showCode;
          }
        }]);

        return ApplicationInfoComponent;
      }();

      ApplicationInfoComponent.ctorParameters = function () {
        return [];
      };

      ApplicationInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'application-info',
        template: _raw_loader_application_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_application_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ApplicationInfoComponent);
      /***/
    },

    /***/
    "d3/m":
    /*!*****************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/tabbed-section/tabbed-section.component.html ***!
      \*****************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function d3M(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n    <h1>Basic Example - Tabs stick at top - Underlined</h1>\n    <dxc-tabbed-section [sections] =\"sections\" stickAtPx=\"0\">\n    <div id=\"tab1-selector0\" style=\"height: 500px;\">content 1</div>\n    <div id=\"tab2-selector1\" style=\"height: 500px;\">content 2</div>\n    <div id=\"tab3-selector2\" style=\"height: 500px;\">content 3</div>\n    </dxc-tabbed-section>\n</div>";
      /***/
    },

    /***/
    "dSMj":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/slider/slider-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function dSMj(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<h4>Uncontrolled Component</h4>\n  <div className=\"test-case\" id=\"uncontrolled\">\n    <dxc-slider\n    minValue=\"0\"\n    maxValue=\"100\"\n    showLimitsValues=\"true\"\n    showInput=\"true\"\n    name=\"input\"\n    step=\"1\"\n    marks=\"true\"\n    (onChange)=\"onUncontrolledChange($event)\"\n    (onDragEnd)=\"onDragEnd($event)\"\n    margin=\"medium\"\n  ></dxc-slider>\n  </div>\n<div className=\"test-case\" id=\"discrete-slider\">\n  <h4>Discrete Slider</h4>\n  <dxc-slider\n    minValue=\"0\"\n    maxValue=\"50\"\n    showLimitsValues=\"true\"\n    name=\"input\"\n    step=\"5\"\n    marks=\"true\"\n    [value]=\"value\"\n    (onChange)=\"onChange($event)\"\n    margin=\"medium\"\n  ></dxc-slider>\n</div>\n<div className=\"test-case\" id=\"continuous-slider\">\n  <h4>Continuous Slider</h4>\n  <dxc-slider\n    minValue=\"0\"\n    maxValue=\"100\"\n    showLimitsValues=\"true\"\n    name=\"input\"\n    step=\"1\"\n    [value]=\"value\"\n    (onChange)=\"onChange($event)\"\n    margin=\"medium\"\n  ></dxc-slider>\n</div>\n<div className=\"test-case\" id=\"no-limits-slider\">\n  <h4>Slider without limit values</h4>\n  <dxc-slider\n    minValue=\"0\"\n    maxValue=\"100\"\n    name=\"input\"\n    step=\"1\"\n    [value]=\"value\"\n    (onChange)=\"onChange($event)\"\n    margin=\"medium\"\n  ></dxc-slider>\n</div>\n<div className=\"test-case\" id=\"input-slider\">\n  <h4>Slider with input</h4>\n  <dxc-slider\n    minValue=\"0\"\n    maxValue=\"50\"\n    showLimitsValues=\"true\"\n    showInput=\"true\"\n    name=\"input\"\n    step=\"5\"\n    [value]=\"value\"\n    marks=\"true\"\n    (onChange)=\"onChange($event)\"\n    onDragEnd=\"onDragEnd\"\n    margin=\"medium\"\n  ></dxc-slider>\n</div>\n<div className=\"test-case\" id=\"disabled-slider\">\n  <h4>Disabled slider</h4>\n  <dxc-slider\n    minValue=\"0\"\n    maxValue=\"100\"\n    showLimitsValues=\"true\"\n    name=\"input\"\n    [value]=\"value\"\n    (onChange)=\"onChange($event)\"\n    disabled=\"true\"\n    margin=\"medium\"\n  ></dxc-slider>\n</div>\n<div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"medium-size-slider\">\n    <h5>Medium size</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      size=\"medium\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"large-size-slider\">\n    <h5>Large size</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      size=\"large\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size-slider\">\n    <h5>FillParent size</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      size=\"fillParent\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"fitContent-size-slider\">\n    <h5>FitContent size</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      size=\"fitContent\"\n    ></dxc-slider>\n  </div>\n</div>\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"xxsmall\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"xsmall\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>small margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"small\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"medium\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"large\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"xlarge\"\n    ></dxc-slider>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-slider\n      minValue=\"0\"\n      maxValue=\"100\"\n      showLimitsValues=\"true\"\n      showInput=\"false\"\n      name=\"input\"\n      step=\"1\"\n      margin=\"xxlarge\"\n    ></dxc-slider>\n  </div>\n</div>";
      /***/
    },

    /***/
    "dsOm":
    /*!**********************************************************!*\
      !*** ./src/app/pages/paginator/paginator.component.scss ***!
      \**********************************************************/

    /*! exports provided: default */

    /***/
    function dsOm(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3BhZ2luYXRvci9wYWdpbmF0b3IuY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "e1Xq":
    /*!**********************************************!*\
      !*** ./src/app/pages/box/box.component.scss ***!
      \**********************************************/

    /*! exports provided: default */

    /***/
    function e1Xq(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2JveC9ib3guY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "e9hV":
    /*!**************************************************************!*\
      !*** ./src/app/pages/inputText/text-input-info.component.ts ***!
      \**************************************************************/

    /*! exports provided: TextInputInfoComponent */

    /***/
    function e9hV(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "TextInputInfoComponent", function () {
        return TextInputInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_text_input_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./text-input-info.component.html */
      "IvZl");
      /* harmony import */


      var _text_input_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./text-input-info.component.scss */
      "vrpa");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var rxjs__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! rxjs */
      "+kfY");
      /* harmony import */


      var rxjs_operators__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! rxjs/operators */
      "0Wlh");

      var TextInputInfoComponent = /*#__PURE__*/function () {
        function TextInputInfoComponent() {
          _classCallCheck(this, TextInputInfoComponent);

          this.inputValue = "Testing";
          this.options = ["One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight"];
          this.filteredOptions = new rxjs__WEBPACK_IMPORTED_MODULE_4__["BehaviorSubject"](this.options);
          this.error = "true";
          this.autocompleteAsync = this.autocompleteAsync.bind(this);
        }

        _createClass(TextInputInfoComponent, [{
          key: "onBlur",
          value: function onBlur(value) {
            console.log("Blur event " + value);
          }
        }, {
          key: "onChangeControlled",
          value: function onChangeControlled(value) {
            console.log(value);
          }
        }, {
          key: "onChange",
          value: function onChange(value) {
            this.inputValue = value;
          }
        }, {
          key: "onChangeUncontrolled",
          value: function onChangeUncontrolled(value) {
            console.log("Change uncontrolled event " + value);
          }
        }, {
          key: "onPrefixClick",
          value: function onPrefixClick() {
            console.log("onPrefixClick event");
          }
        }, {
          key: "onSuffixClick",
          value: function onSuffixClick() {
            console.log("onSuffixClick Clicked");
          }
        }, {
          key: "autocompleteAsync",
          value: function autocompleteAsync(inputValue) {
            this.filteredOptions.next(this.options.filter(function (option) {
              return option.toLowerCase().includes(inputValue.toLowerCase());
            }));
            return this.filteredOptions.pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_5__["switchMap"])(function (options) {
              return Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(options).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_5__["delay"])(1000));
            }));
          }
        }]);

        return TextInputInfoComponent;
      }();

      TextInputInfoComponent.ctorParameters = function () {
        return [];
      };

      TextInputInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "text-info",
        template: _raw_loader_text_input_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_text_input_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], TextInputInfoComponent);
      /***/
    },

    /***/
    "ePd2":
    /*!*******************************!*\
      !*** ./src/app/components.ts ***!
      \*******************************/

    /*! exports provided: Components */

    /***/
    function ePd2(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "Components", function () {
        return Components;
      });
      /* harmony import */


      var _pages_slider_slider_info_component__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! ./pages/slider/slider-info.component */
      "/Ta7");
      /* harmony import */


      var _pages_checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! ./pages/checkbox/checkbox-info.component */
      "axX4");
      /* harmony import */


      var _pages_dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./pages/dialog/dialog-info.component */
      "uaw7");
      /* harmony import */


      var _pages_header_header_info_component__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! ./pages/header/header-info.component */
      "KWYI");
      /* harmony import */


      var _pages_button_button_info_component__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(
      /*! ./pages/button/button-info.component */
      "Urs+");
      /* harmony import */


      var _pages_date_date_info_component__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(
      /*! ./pages/date/date-info.component */
      "k81G");
      /* harmony import */


      var _pages_radio_radio_info_component__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(
      /*! ./pages/radio/radio-info.component */
      "kLFc");
      /* harmony import */


      var _pages_select_select_info_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(
      /*! ./pages/select/select-info.component */
      "6GPg");
      /* harmony import */


      var _pages_spinner_spinner_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(
      /*! ./pages/spinner/spinner.component */
      "8LE0");
      /* harmony import */


      var _pages_switch_switch_info_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(
      /*! ./pages/switch/switch-info.component */
      "hrMF");
      /* harmony import */


      var _pages_dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(
      /*! ./pages/dropdown/dropdown-info.component */
      "AoQK");
      /* harmony import */


      var _pages_inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(
      /*! ./pages/inputText/text-input-info.component */
      "e9hV");
      /* harmony import */


      var _pages_footer_footer_info_component__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(
      /*! ./pages/footer/footer-info.component */
      "Lu30");
      /* harmony import */


      var _pages_table_table_info_component__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(
      /*! ./pages/table/table-info.component */
      "5cYm");
      /* harmony import */


      var _pages_progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(
      /*! ./pages/progressBar/progressBar-info.component */
      "ra27");
      /* harmony import */


      var _pages_tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(
      /*! ./pages/tabs/tabs-info.component */
      "Wydo");
      /* harmony import */


      var _pages_accordion_accordion_component__WEBPACK_IMPORTED_MODULE_16__ = __webpack_require__(
      /*! ./pages/accordion/accordion.component */
      "GMrD");
      /* harmony import */


      var _pages_alert_alert_component__WEBPACK_IMPORTED_MODULE_17__ = __webpack_require__(
      /*! ./pages/alert/alert.component */
      "0081");
      /* harmony import */


      var _pages_box_box_component__WEBPACK_IMPORTED_MODULE_18__ = __webpack_require__(
      /*! ./pages/box/box.component */
      "rOP9");
      /* harmony import */


      var _pages_all_all_component__WEBPACK_IMPORTED_MODULE_19__ = __webpack_require__(
      /*! ./pages/all/all.component */
      "AGRn");
      /* harmony import */


      var _pages_card_card_info_component__WEBPACK_IMPORTED_MODULE_20__ = __webpack_require__(
      /*! ./pages/card/card-info.component */
      "Kd+h");
      /* harmony import */


      var _pages_tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_21__ = __webpack_require__(
      /*! ./pages/tag-info/tag-info.component */
      "bcK3");
      /* harmony import */


      var _pages_tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_22__ = __webpack_require__(
      /*! ./pages/tabbed-section/tabbed-section.component */
      "9cCC");
      /* harmony import */


      var _pages_paginator_paginator_component__WEBPACK_IMPORTED_MODULE_23__ = __webpack_require__(
      /*! ./pages/paginator/paginator.component */
      "SA0C");
      /* harmony import */


      var _pages_link_link_info_component__WEBPACK_IMPORTED_MODULE_24__ = __webpack_require__(
      /*! ./pages/link/link-info.component */
      "Q9UC");
      /* harmony import */


      var _pages_sidenav_sidenav_info_component__WEBPACK_IMPORTED_MODULE_25__ = __webpack_require__(
      /*! ./pages/sidenav/sidenav-info.component */
      "PCsL");
      /* harmony import */


      var _pages_wizard_wizard_component__WEBPACK_IMPORTED_MODULE_26__ = __webpack_require__(
      /*! ./pages/wizard/wizard.component */
      "Hq3K");
      /* harmony import */


      var _pages_upload_upload_component__WEBPACK_IMPORTED_MODULE_27__ = __webpack_require__(
      /*! ./pages/upload/upload.component */
      "URyJ");
      /* harmony import */


      var _pages_heading_heading_info_component__WEBPACK_IMPORTED_MODULE_28__ = __webpack_require__(
      /*! ./pages/heading/heading-info.component */
      "vFgz");
      /* harmony import */


      var _pages_resultset_table_resultset_table_component__WEBPACK_IMPORTED_MODULE_29__ = __webpack_require__(
      /*! ./pages/resultset-table/resultset-table.component */
      "WCl4");
      /* harmony import */


      var _pages_textarea_textarea_info_component__WEBPACK_IMPORTED_MODULE_30__ = __webpack_require__(
      /*! ./pages/textarea/textarea-info.component */
      "T1wy");
      /* harmony import */


      var _pages_standard_application_info_component__WEBPACK_IMPORTED_MODULE_31__ = __webpack_require__(
      /*! ./pages/standard/application-info.component */
      "d0wp");
      /* harmony import */


      var _pages_chip_chip_component__WEBPACK_IMPORTED_MODULE_32__ = __webpack_require__(
      /*! ./pages/chip/chip.component */
      "obcT");
      /* harmony import */


      var _pages_toggle_group_toggle_group_info_component__WEBPACK_IMPORTED_MODULE_33__ = __webpack_require__(
      /*! ./pages/toggle-group/toggle-group-info.component */
      "aVTN");
      /* harmony import */


      var _pages_accordion_group_accordion_group_component__WEBPACK_IMPORTED_MODULE_34__ = __webpack_require__(
      /*! ./pages/accordion-group/accordion-group.component */
      "9XYi");

      var Components = [{
        name: 'Accordion',
        route: 'accordion',
        component: _pages_accordion_accordion_component__WEBPACK_IMPORTED_MODULE_16__["AccordionComponent"]
      }, {
        name: 'Accordion Group',
        route: 'accordion-group',
        component: _pages_accordion_group_accordion_group_component__WEBPACK_IMPORTED_MODULE_34__["AccordionGroupComponent"]
      }, {
        name: 'Alert',
        route: 'alert',
        component: _pages_alert_alert_component__WEBPACK_IMPORTED_MODULE_17__["AlertComponent"]
      }, {
        name: 'Box',
        route: 'box',
        component: _pages_box_box_component__WEBPACK_IMPORTED_MODULE_18__["BoxComponent"]
      }, {
        name: 'Button',
        route: 'button',
        component: _pages_button_button_info_component__WEBPACK_IMPORTED_MODULE_4__["ButtonInfoComponent"]
      }, {
        name: 'Card',
        route: 'card',
        component: _pages_card_card_info_component__WEBPACK_IMPORTED_MODULE_20__["CardInfoComponent"]
      }, {
        name: 'Checkbox',
        route: 'checkbox',
        component: _pages_checkbox_checkbox_info_component__WEBPACK_IMPORTED_MODULE_1__["CheckboxInfoComponent"]
      }, {
        name: 'Chip',
        route: 'chip',
        component: _pages_chip_chip_component__WEBPACK_IMPORTED_MODULE_32__["ChipComponent"]
      }, {
        name: 'Date',
        route: 'date',
        component: _pages_date_date_info_component__WEBPACK_IMPORTED_MODULE_5__["DateInfoComponent"]
      }, {
        name: 'Dialog',
        route: 'dialog',
        component: _pages_dialog_dialog_info_component__WEBPACK_IMPORTED_MODULE_2__["DialogInfoComponent"]
      }, {
        name: 'Dropdown',
        route: 'dropdown',
        component: _pages_dropdown_dropdown_info_component__WEBPACK_IMPORTED_MODULE_10__["DropdownInfoComponent"]
      }, {
        name: 'Footer',
        route: 'footer',
        component: _pages_footer_footer_info_component__WEBPACK_IMPORTED_MODULE_12__["FooterInfoComponent"]
      }, {
        name: 'Header',
        route: 'header',
        component: _pages_header_header_info_component__WEBPACK_IMPORTED_MODULE_3__["HeaderInfoComponent"]
      }, {
        name: 'Heading',
        route: 'heading',
        component: _pages_heading_heading_info_component__WEBPACK_IMPORTED_MODULE_28__["HeadingInfoComponent"]
      }, {
        name: 'Input Text',
        route: 'input_text',
        component: _pages_inputText_text_input_info_component__WEBPACK_IMPORTED_MODULE_11__["TextInputInfoComponent"]
      }, {
        name: 'Link',
        route: 'link',
        component: _pages_link_link_info_component__WEBPACK_IMPORTED_MODULE_24__["LinkInfoComponent"]
      }, {
        name: 'Paginator',
        route: 'paginator',
        component: _pages_paginator_paginator_component__WEBPACK_IMPORTED_MODULE_23__["PaginatorComponent"]
      }, {
        name: 'Progress Bar',
        route: 'progress',
        component: _pages_progressBar_progressBar_info_component__WEBPACK_IMPORTED_MODULE_14__["ProgressInfoComponent"]
      }, {
        name: 'Radio',
        route: 'radio',
        component: _pages_radio_radio_info_component__WEBPACK_IMPORTED_MODULE_6__["RadioInfoComponent"]
      }, {
        name: 'Resultset Table',
        route: 'resultsettable',
        component: _pages_resultset_table_resultset_table_component__WEBPACK_IMPORTED_MODULE_29__["ResultsetTableComponent"]
      }, {
        name: 'Select',
        route: 'select',
        component: _pages_select_select_info_component__WEBPACK_IMPORTED_MODULE_7__["SelectInfoComponent"]
      }, {
        name: 'Sidenav',
        route: 'sidenav',
        component: _pages_sidenav_sidenav_info_component__WEBPACK_IMPORTED_MODULE_25__["SidenavInfoComponent"]
      }, {
        name: 'Slider',
        route: 'slider',
        component: _pages_slider_slider_info_component__WEBPACK_IMPORTED_MODULE_0__["SliderInfoComponent"]
      }, {
        name: 'Spinner',
        route: 'spinner',
        component: _pages_spinner_spinner_component__WEBPACK_IMPORTED_MODULE_8__["SpinnerInfoComponent"]
      }, {
        name: 'Standard Layout',
        route: 'standard',
        component: _pages_standard_application_info_component__WEBPACK_IMPORTED_MODULE_31__["ApplicationInfoComponent"]
      }, {
        name: 'Switch',
        route: 'switch',
        component: _pages_switch_switch_info_component__WEBPACK_IMPORTED_MODULE_9__["SwitchInfoComponent"]
      }, {
        name: 'Table',
        route: 'table',
        component: _pages_table_table_info_component__WEBPACK_IMPORTED_MODULE_13__["TableInfoComponent"]
      }, {
        name: 'Tabs',
        route: 'tabs',
        component: _pages_tabs_tabs_info_component__WEBPACK_IMPORTED_MODULE_15__["TabsInfoComponent"]
      }, {
        name: 'TabbedSection',
        route: 'tabbedSection',
        component: _pages_tabbed_section_tabbed_section_component__WEBPACK_IMPORTED_MODULE_22__["TabbedSectionComponent"]
      }, {
        name: 'Tags',
        route: 'tags',
        component: _pages_tag_info_tag_info_component__WEBPACK_IMPORTED_MODULE_21__["TagInfoComponent"]
      }, {
        name: 'Textarea',
        route: 'textarea',
        component: _pages_textarea_textarea_info_component__WEBPACK_IMPORTED_MODULE_30__["TextareaInfoComponent"]
      }, {
        name: 'ToggleGroup',
        route: 'togglegroup',
        component: _pages_toggle_group_toggle_group_info_component__WEBPACK_IMPORTED_MODULE_33__["ToggleGroupInfoComponent"]
      }, {
        name: 'Upload',
        route: 'upload',
        component: _pages_upload_upload_component__WEBPACK_IMPORTED_MODULE_27__["UploadComponent"]
      }, {
        name: 'Wizard',
        route: 'wizard',
        component: _pages_wizard_wizard_component__WEBPACK_IMPORTED_MODULE_26__["WizardComponent"]
      }, {
        name: 'All',
        route: 'all',
        component: _pages_all_all_component__WEBPACK_IMPORTED_MODULE_19__["AllComponent"]
      }];
      /***/
    },

    /***/
    "hrMF":
    /*!*******************************************************!*\
      !*** ./src/app/pages/switch/switch-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: SwitchInfoComponent */

    /***/
    function hrMF(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "SwitchInfoComponent", function () {
        return SwitchInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_switch_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./switch-info.component.html */
      "6JcF");
      /* harmony import */


      var _switch_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./switch-info.component.scss */
      "aA4D");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var SwitchInfoComponent = /*#__PURE__*/function () {
        function SwitchInfoComponent() {
          _classCallCheck(this, SwitchInfoComponent);

          this.checked = false;
        }

        _createClass(SwitchInfoComponent, [{
          key: "onChange",
          value: function onChange($event) {
            this.checked = $event;
            console.log($event);
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(value) {
            console.debug("uncontrolled change: " + value);
          }
        }]);

        return SwitchInfoComponent;
      }();

      SwitchInfoComponent.ctorParameters = function () {
        return [];
      };

      SwitchInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'switch-info',
        template: _raw_loader_switch_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_switch_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], SwitchInfoComponent);
      /***/
    },

    /***/
    "imP4":
    /*!*******************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/accordion-group/accordion-group.component.html ***!
      \*******************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function imP4(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group Uncontrolled Basic</h4>\n    <dxc-accordion-group margin=\"medium\">\n      <dxc-accordion label=\"Label 1\">\n        <dxc-accordion-group>\n          <dxc-accordion label=\"Label 1.1\">\n            <dxc-accordion label=\"Label 1.1.1\" padding=\"medium\" margin=\"small\">\n              <div>\n                Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n                Suspendisse malesuada lacus ex, sit amet blandit leo lobortis\n                eget.\n              </div>\n            </dxc-accordion>\n            <dxc-accordion label=\"Label 1.1.2\" padding=\"medium\" margin=\"small\">\n              <div>\n                Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n                Suspendisse malesuada lacus ex, sit amet blandit leo lobortis\n                eget.\n              </div>\n            </dxc-accordion>\n          </dxc-accordion>\n          <dxc-accordion label=\"Label 1.2\">\n            <div>\n              Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n              Suspendisse malesuada lacus ex, sit amet blandit leo lobortis\n              eget.\n            </div>\n          </dxc-accordion>\n        </dxc-accordion-group>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 2\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n          Suspendisse malesuada lacus ex, sit amet blandit leo lobortis\n          eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 3\">\n        <dxc-accordion label=\"Label 3.1\">\n          <div>\n            Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n            Suspendisse malesuada lacus ex, sit amet blandit leo lobortis\n            eget.\n          </div>\n        </dxc-accordion>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group Uncontrolled with undefined ActiveIndex</h4>\n    <dxc-accordion-group margin=\"medium\" [indexActive]=\"undefined\">\n      <dxc-accordion label=\"Label 3\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 4\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group on Close Controlled</h4>\n    <dxc-accordion-group\n      margin=\"medium\"\n      [indexActive]=\"0\"\n      (onActiveChange)=\"onCloseControlled($event)\"\n    >\n      <dxc-accordion label=\"Label 5\" padding=\"medium\" margin=\"large\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 6\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group Controlled with static index active</h4>\n    <dxc-accordion-group margin=\"medium\" [indexActive]=\"0\">\n      <dxc-accordion label=\"Label 7\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 8\" padding=\"medium\" disabled>\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group Controlled with static index active and function</h4>\n    <dxc-accordion-group\n      margin=\"medium\"\n      [indexActive]=\"null\"\n      (onActiveChange)=\"changeIsExpanded($event)\"\n    >\n      <dxc-accordion label=\"Label 9\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 10\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Accordion Group Uncontrolled with funtion onActiveChange</h4>\n    <dxc-accordion-group\n      margin=\"medium\"\n      (onActiveChange)=\"changeIsExpanded($event)\"\n    >\n      <dxc-accordion label=\"Label 11\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 12\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n  <div className=\"test-case\" id=\"default-accordion\">\n    <h4>Disabled Accordion Group</h4>\n    <dxc-accordion-group\n      margin=\"medium\"\n      (onActiveChange)=\"changeIsExpanded($event)\"\n      [disabled]=\"true\"\n    >\n      <dxc-accordion label=\"Label 13\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n      <dxc-accordion label=\"Label 14\" padding=\"medium\">\n        <div>\n          Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse\n          malesuada lacus ex, sit amet blandit leo lobortis eget.\n        </div>\n      </dxc-accordion>\n    </dxc-accordion-group>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "jWbV":
    /*!*******************************************************!*\
      !*** ./src/app/pages/table/table-info.component.scss ***!
      \*******************************************************/

    /*! exports provided: default */

    /***/
    function jWbV(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RhYmxlL3RhYmxlLWluZm8uY29tcG9uZW50LnNjc3MifQ== */";
      /***/
    },

    /***/
    "k81G":
    /*!***************************************************!*\
      !*** ./src/app/pages/date/date-info.component.ts ***!
      \***************************************************/

    /*! exports provided: DateInfoComponent */

    /***/
    function k81G(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "DateInfoComponent", function () {
        return DateInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_date_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./date-info.component.html */
      "uSpx");
      /* harmony import */


      var _date_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./date-info.component.scss */
      "OjkU");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var DateInfoComponent = /*#__PURE__*/function () {
        function DateInfoComponent() {
          _classCallCheck(this, DateInfoComponent);

          this.inputValue = "1995/12/03";
          this.isInvalidDate = false;
        }

        _createClass(DateInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "onChange",
          value: function onChange(event) {
            this.inputValue = event.stringValue;
            console.log('change: ' + JSON.stringify(event));
            this.checkDate(event.dateValue);
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(event) {
            console.log('uncontrolledchange: ' + JSON.stringify(event));
          }
        }, {
          key: "checkDate",
          value: function checkDate(dateValue) {
            this.isInvalidDate = dateValue ? false : true;
          }
        }]);

        return DateInfoComponent;
      }();

      DateInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'date-info',
        template: _raw_loader_date_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_date_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      })], DateInfoComponent);
      /***/
    },

    /***/
    "kLFc":
    /*!*****************************************************!*\
      !*** ./src/app/pages/radio/radio-info.component.ts ***!
      \*****************************************************/

    /*! exports provided: RadioInfoComponent */

    /***/
    function kLFc(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "RadioInfoComponent", function () {
        return RadioInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_radio_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./radio-info.component.html */
      "uob8");
      /* harmony import */


      var _radio_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./radio-info.component.scss */
      "JERj");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var RadioInfoComponent = /*#__PURE__*/function () {
        function RadioInfoComponent() {
          _classCallCheck(this, RadioInfoComponent);

          this.checked = false;
        }

        _createClass(RadioInfoComponent, [{
          key: "onChange",
          value: function onChange(value) {
            this.checked = value;
            console.debug(value);
          }
        }, {
          key: "onUncontrolledChange",
          value: function onUncontrolledChange(value) {
            console.debug("uncontrolled change: " + value);
          }
        }]);

        return RadioInfoComponent;
      }();

      RadioInfoComponent.ctorParameters = function () {
        return [];
      };

      RadioInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'radio-info',
        template: _raw_loader_radio_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_radio_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], RadioInfoComponent);
      /***/
    },

    /***/
    "mzOX":
    /*!*********************************************************!*\
      !*** ./src/app/pages/footer/footer-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function mzOX(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL2Zvb3Rlci9mb290ZXItaW5mby5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "n4Yj":
    /*!*****************************************************!*\
      !*** ./src/app/pages/tabs/tabs-info.component.scss ***!
      \*****************************************************/

    /*! exports provided: default */

    /***/
    function n4Yj(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RhYnMvdGFicy1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    },

    /***/
    "nOH7":
    /*!*****************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/tag-info/tag-info.component.html ***!
      \*****************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function nOH7(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n    <h1>Basic Example</h1>\n    <dxc-tag  margin=\"medium\" \n        label=\"DXC Technology\">\n        <dxc-tag-icon>\n          <img [src]=\"img\"/>\n        </dxc-tag-icon>\n    </dxc-tag>\n    <dxc-tag\n        margin=\"medium\"\n        [iconSrc]=\"img\"\n        label=\"DXC Technology\"\n        iconBgColor=\"#6B4187\"\n      ></dxc-tag>\n      <dxc-tag\n        margin=\"medium\"\n        [iconSrc]=\"img\"\n        label=\"DXC Technology\"\n        labelPosition=\"before\"\n      ></dxc-tag>\n</div>\n<div>\n        <h1>Action Example</h1>\n        <dxc-tag  margin=\"medium\" \n            [iconSrc]=\"img\"\n            label=\"DXC Technology\"\n            (onClick)=\"onClick()\"\n            >\n        </dxc-tag>\n        <dxc-tag\n            margin=\"medium\"\n            [iconSrc]=\"img\"\n            label=\"DXC Technology\"\n            iconBgColor=\"#6B4187\"\n            (onClick)=\"onClick()\"\n\n          ></dxc-tag>\n          <dxc-tag\n            margin=\"medium\"\n            [iconSrc]=\"img\"\n            label=\"DXC Technology\"\n            labelPosition=\"before\"\n            (onClick)=\"onClick()\"\n          ></dxc-tag>\n    </div>\n    <div>\n\n            <h1>Tag with link</h1>\n            <dxc-tag\n            margin=\"medium\"\n            [iconSrc]=\"img\"\n            label=\"DXC Technology\"\n            linkHref=\"https://www.dxc.com\"\n          ></dxc-tag>\n    </div>";
      /***/
    },

    /***/
    "obcT":
    /*!**********************************************!*\
      !*** ./src/app/pages/chip/chip.component.ts ***!
      \**********************************************/

    /*! exports provided: ChipComponent */

    /***/
    function obcT(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ChipComponent", function () {
        return ChipComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_chip_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./chip.component.html */
      "DAvf");
      /* harmony import */


      var _chip_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./chip.component.scss */
      "8gm/");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ChipComponent = /*#__PURE__*/function () {
        function ChipComponent() {
          _classCallCheck(this, ChipComponent);

          this.iconPath = './assets/images/home.svg';
        }

        _createClass(ChipComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }, {
          key: "onClick",
          value: function onClick() {
            console.log("Click");
          }
        }]);

        return ChipComponent;
      }();

      ChipComponent.ctorParameters = function () {
        return [];
      };

      ChipComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'chip-info',
        template: _raw_loader_chip_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_chip_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ChipComponent);
      /***/
    },

    /***/
    "pall":
    /*!****************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/progressBar/progressBar-info.component.html ***!
      \****************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function pall(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"label-progress\">\n  <h4>With label</h4>\n  <dxc-progressbar\n    showValue=\"true\"\n    value=\"66\"\n    label=\"loading\"\n  ></dxc-progressbar>\n</div>\n<div className=\"test-case\" id=\"determinate-progressbar\">\n  <h4>Determinate default Progress Bar</h4>\n  <dxc-progressbar value=\"25\" label=\"loading\"></dxc-progressbar>\n</div>\n<div className=\"test-case\" id=\"undeterminate-progressbar\">\n  <h4>Undeterminate default Progress Bar</h4>\n  <dxc-progressbar label=\"loading\"></dxc-progressbar>\n</div>\n<div className=\"test-case\" id=\"overlay-progressbar\">\n  <h4>Progress Bar Overlay</h4>\n  <dxc-button\n    label=\"SHOW PROGRESS BAR FOR 3 SECONDS\"\n    (onClick)=\"showProgressbar()\"\n    margin=\"medium\"\n  ></dxc-button>\n\n  <dxc-progressbar\n    *ngIf=\"isVisible\"\n    margin=\"medium\"\n    label=\"Loading...\"\n    overlay=\"true\"\n  >\n  </dxc-progressbar>\n</div>\n<div>\n  <div>\n    <h4>Margins</h4>\n    <div className=\"test-case\" id=\"xxsmall-margin\">\n      <h5>xxsmall margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"xxsmall\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"xsmall-margin\">\n      <h5>xsmall margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"xsmall\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"small-margin\">\n      <h5>small margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"small\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"medium-margin\">\n      <h5>medium margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"medium\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"large-margin\">\n      <h5>large margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"large\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"xlarge-margin\">\n      <h5>xlarge margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"xlarge\"\n      ></dxc-progressbar>\n    </div>\n    <div className=\"test-case\" id=\"xxlarge-margin\">\n      <h5>xxlarge margin</h5>\n      <dxc-progressbar\n        showValue=\"true\"\n        value=\"66\"\n        margin=\"xxlarge\"\n      ></dxc-progressbar>\n    </div>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "qBL6":
    /*!*******************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/all/all.component.html ***!
      \*******************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function qBL6(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div class=\"tests-container\">\n    <app-accordion></app-accordion>\n    <app-alert></app-alert>\n    <box-info></box-info>\n    <button-info></button-info>\n    <card-info></card-info>\n    <checkbox-info></checkbox-info>\n    <date-info></date-info>\n    <dialog-info></dialog-info>\n    <dropdown-info></dropdown-info>\n    <footer-info></footer-info>\n    <header-info></header-info>\n    <heading-info></heading-info>\n    <text-info></text-info>\n    <link-info></link-info>\n    <app-paginator></app-paginator>\n    <progressBar-info></progressBar-info>\n    <radio-info></radio-info>\n    <resultset-table-info></resultset-table-info>\n    <select-info></select-info>\n    <sidenav-info></sidenav-info>\n    <slider-info></slider-info>\n    <spinner-info></spinner-info>\n    <switch-info></switch-info>\n    <app-tabbed-section></app-tabbed-section>\n    <table-info></table-info>\n    <tabs-info></tabs-info>\n    <app-tag-info></app-tag-info>\n    <textarea-info></textarea-info>\n    <app-upload></app-upload>\n    <app-wizard></app-wizard>\n</div>\n";
      /***/
    },

    /***/
    "qz8f":
    /*!*********************************************************************!*\
      !*** ./src/app/pages/toggle-group/toggle-group-info.component.scss ***!
      \*********************************************************************/

    /*! exports provided: default */

    /***/
    function qz8f(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3RvZ2dsZS1ncm91cC90b2dnbGUtZ3JvdXAtaW5mby5jb21wb25lbnQuc2NzcyJ9 */";
      /***/
    },

    /***/
    "r9Ly":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/button/button-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function r9Ly(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <h4>Disabled</h4>\n  <dxc-button mode=\"primary\" label=\"Small\" [disabled]=\"true\" margin=\"small\"></dxc-button>\n  <dxc-button mode=\"secondary\" label=\"Small\" [disabled]=\"true\" margin=\"small\"></dxc-button>\n  <dxc-button mode=\"text\" label=\"Small\" [disabled]=\"true\" margin=\"small\"></dxc-button>\n  <h4>Sizes</h4>\n  <div class=\"test-case\" id=\"small-size\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"Small\"\n      (onClick)=\"(onClick)\"\n      size=\"small\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"medium-size\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"Medium\"\n      (onClick)=\"(onClick)\"\n      size=\"medium\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"large-size\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"Large\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"fitContent-size\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"Fit Content\"\n      (onClick)=\"(onClick)\"\n      size=\"fitContent\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"fillParent-size\" style=\"width: 500px\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"Fill Parent\"\n      (onClick)=\"(onClick)\"\n      size=\"fillParent\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n</div>\n<div>\n  <h4>Margins</h4>\n  <div class=\"test-case\" id=\"xxsmall-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"xxsmall\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"xxsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"xsmall-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"xsmall\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"small-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"small\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"small\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"medium-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"medium\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"medium\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"large-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"large\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"large\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"xlarge-margin\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"xlarge\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"xlarge\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"xxlarge\">\n    <dxc-button\n      mode=\"primary\"\n      label=\"xxlarge\"\n      (onClick)=\"(onClick)\"\n      size=\"large\"\n      margin=\"xxlarge\"\n    ></dxc-button>\n  </div>\n</div>\n<div>\n  <div class=\"test-case\" id=\"primary-single-line\">\n    <h4>Primary button single line</h4>\n    <dxc-button\n      mode=\"primary\"\n      label=\"Button\"\n      (onClick)=\"(onClick)\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"primary-max-line-icon-after\">\n    <h4>Primary button size medium - Label max size single line icon after</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"SVG\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/favorite.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    >\n      <dxc-button-icon>\n        <svg\n          version=\"1.1\"\n          xmlns=\"http://www.w3.org/2000/svg\"\n          xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n          x=\"0px\"\n          y=\"0px\"\n          width=\"24px\"\n          height=\"24px\"\n          viewBox=\"0 0 24 24\"\n          enable-background=\"new 0 0 24 24\"\n          xml:space=\"preserve\"\n          fill=\"currentColor\"\n        >\n          <g id=\"Bounding_Box\">\n            <rect fill=\"none\" width=\"24\" height=\"24\" />\n          </g>\n          <g id=\"Master\">\n            <path\n              d=\"M19,9.3V4h-3v2.6L12,3L2,12h3v8h5v-6h4v6h5v-8h3L19,9.3z M10,10c0-1.1,0.9-2,2-2s2,0.9,2,2H10z\"\n            />\n          </g>\n        </svg>\n      </dxc-button-icon>\n    </dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"primary-max-line-icon-before\">\n    <h4>Primary button size medium - Label max size single line icon before</h4>\n    <dxc-button\n      mode=\"primary\"\n      label=\"IMG\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    >\n      <dxc-button-icon>\n        <img src=\"./assets/images/home.svg\" />\n      </dxc-button-icon>\n    </dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"primary-min-multiline-icon-after\">\n    <h4>Primary button size medium - Label min size multi line icon after</h4>\n    <dxc-button\n      mode=\"primary\"\n      label=\"ButL\"\n      iconPosition=\"after\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"primary-min-multiline-icon-before\">\n    <h4>Primary button size medium - Label min size multi line icon before</h4>\n    <dxc-button\n      mode=\"primary\"\n      label=\"ButM\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n</div>\n<div>\n  <div class=\"test-case\" id=\"secondary-single-line\">\n    <h4>Secondary button single line</h4>\n    <dxc-button\n      mode=\"secondary\"\n      label=\"Button\"\n      (onClick)=\"(onClick)\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"secondary-max-line-icon-after\">\n    <h4>\n      Secondary button size medium - Label max size single line icon after\n    </h4>\n    <dxc-button\n      mode=\"secondary\"\n      label=\"But\"\n      iconPosition=\"after\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"secondary-max-line-icon-before\">\n    <h4>\n      Secondary button size medium - Label max size single line icon before\n    </h4>\n    <dxc-button\n      mode=\"secondary\"\n      label=\"But\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"secondary-min-multiline-icon-after\">\n    <h4>Secondary button size medium - Label min size multi line icon after</h4>\n    <dxc-button\n      mode=\"secondary\"\n      label=\"ButL\"\n      iconPosition=\"after\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"secondary-min-multiline-icon-before\">\n    <h4>\n      Secondary button size medium - Label min size multi line icon before\n    </h4>\n    <dxc-button\n      mode=\"secondary\"\n      label=\"ButM\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n</div>\n<div>\n  <div class=\"test-case\" id=\"text-single-line\">\n    <h4>Text button single line</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"Button\"\n      (onClick)=\"(onClick)\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"text-max-line-icon-after\">\n    <h4>Text button size medium - Label max size single line icon after</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"But\"\n      iconPosition=\"after\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"text-max-line-icon-before\">\n    <h4>Text button size medium - Label max size single line icon before</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"But\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"text-min-multiline-icon-after\">\n    <h4>Text button size medium - Label min size multi line icon after</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"ButL\"\n      iconPosition=\"after\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n  <div class=\"test-case\" id=\"text-min-multiline-icon-before\">\n    <h4>Text button size medium - Label min size multi line icon before</h4>\n    <dxc-button\n      mode=\"text\"\n      label=\"ButM\"\n      iconPosition=\"before\"\n      (onClick)=\"(onClick)\"\n      iconSrc=\"./assets/images/home.svg\"\n      size=\"medium\"\n      margin=\"xsmall\"\n    ></dxc-button>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "rOP9":
    /*!********************************************!*\
      !*** ./src/app/pages/box/box.component.ts ***!
      \********************************************/

    /*! exports provided: BoxComponent */

    /***/
    function rOP9(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "BoxComponent", function () {
        return BoxComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_box_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./box.component.html */
      "9LxU");
      /* harmony import */


      var _box_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./box.component.scss */
      "e1Xq");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var BoxComponent = /*#__PURE__*/function () {
        function BoxComponent() {
          _classCallCheck(this, BoxComponent);
        }

        _createClass(BoxComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return BoxComponent;
      }();

      BoxComponent.ctorParameters = function () {
        return [];
      };

      BoxComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'box-info',
        template: _raw_loader_box_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_box_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], BoxComponent);
      /***/
    },

    /***/
    "ra27":
    /*!*****************************************************************!*\
      !*** ./src/app/pages/progressBar/progressBar-info.component.ts ***!
      \*****************************************************************/

    /*! exports provided: ProgressInfoComponent */

    /***/
    function ra27(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "ProgressInfoComponent", function () {
        return ProgressInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_progressBar_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./progressBar-info.component.html */
      "pall");
      /* harmony import */


      var _progressBar_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./progressBar-info.component.scss */
      "bCtp");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var ProgressInfoComponent = /*#__PURE__*/function () {
        function ProgressInfoComponent() {
          _classCallCheck(this, ProgressInfoComponent);

          this.isVisible = false;
        }

        _createClass(ProgressInfoComponent, [{
          key: "showProgressbar",
          value: function showProgressbar() {
            var _this4 = this;

            this.isVisible = !this.isVisible;
            setTimeout(function () {
              _this4.isVisible = false;
            }, 3000);
          }
        }]);

        return ProgressInfoComponent;
      }();

      ProgressInfoComponent.ctorParameters = function () {
        return [];
      };

      ProgressInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: "progressBar-info",
        template: _raw_loader_progressBar_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_progressBar_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], ProgressInfoComponent);
      /***/
    },

    /***/
    "sSwc":
    /*!********************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/sidenav/sidenav-info.component.html ***!
      \********************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function sSwc(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<dxc-sidenav padding=\"medium\"> \n    <dxc-sidenav-title>My Title</dxc-sidenav-title>\n    <dxc-sidenav-subtitle>category</dxc-sidenav-subtitle>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n\n    <dxc-sidenav-subtitle>category</dxc-sidenav-subtitle>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n    <dxc-sidenav-link href=\"#\">link</dxc-sidenav-link>\n</dxc-sidenav>\n";
      /***/
    },

    /***/
    "tkVh":
    /*!******************************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/toggle-group/toggle-group-info.component.html ***!
      \******************************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function tkVh(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<dxc-togglegroup [value]=\"values\" (onChange)=\"selectedNew($event)\">\n  <dxc-toggle label=\"test 1\" value=\"1\">\n    <dxc-toggle-icon>\n      <svg\n        xmlns=\"http://www.w3.org/2000/svg\"\n        width=\"24\"\n        height=\"24\"\n        viewBox=\"0 0 24 24\"\n        fill=\"currentColor\"\n      >\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n        <path\n          d=\"M19.35 10.04C18.67 6.59 15.64 4 12 4 9.11 4 6.6 5.64 5.35 8.04 2.34 8.36 0 10.91 0 14c0 3.31 2.69 6 6 6h13c2.76 0 5-2.24 5-5 0-2.64-2.05-4.78-4.65-4.96zM14 13v4h-4v-4H7l5-5 5 5h-3z\"\n        />\n      </svg>\n    </dxc-toggle-icon>\n  </dxc-toggle>\n  <dxc-toggle label=\"test 2\" value=\"2\"></dxc-toggle>\n  <dxc-toggle label=\"test 3\" value=\"3\"></dxc-toggle>\n</dxc-togglegroup>";
      /***/
    },

    /***/
    "u4Ca":
    /*!*********************************************************!*\
      !*** ./src/app/pages/select/select-info.component.scss ***!
      \*********************************************************/

    /*! exports provided: default */

    /***/
    function u4Ca(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "div.dark {\n  background: black;\n}\n\n.dark h2 {\n  color: white;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvc2VsZWN0L3NlbGVjdC1pbmZvLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0UsaUJBQUE7QUFDRjs7QUFHRTtFQUNFLFlBQUE7QUFBSiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3NlbGVjdC9zZWxlY3QtaW5mby5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbImRpdi5kYXJrIHtcbiAgYmFja2dyb3VuZDogYmxhY2s7XG59XG5cbi5kYXJrIHtcbiAgaDIge1xuICAgIGNvbG9yOndoaXRlO1xuICB9XG59Il19 */";
      /***/
    },

    /***/
    "uM8r":
    /*!**********************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/textarea/textarea-info.component.html ***!
      \**********************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function uM8r(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<h3>Default</h3>\n<dxc-textarea\n  label=\"Textarea label\"\n  [value]=\"inputValue\"\n  assistiveText=\"assistive text\"\n  (onChange)=\"onChange($event)\"\n  size=\"fillParent\"\n  margin=\"medium\"\n>\n</dxc-textarea>\n\n<h3>Disabled</h3>\n<dxc-textarea\n  label=\"Textarea label\"\n  [value]=\"inputValue\"\n  assistiveText=\"assistive text\"\n  (onChange)=\"onChange($event)\"\n  margin=\"medium\"\n  disabled=\"true\"\n>\n</dxc-textarea>\n\n<h3>Required</h3>\n<dxc-textarea\n  label=\"Textarea label\"\n  [value]=\"inputValue\"\n  assistiveText=\"assistive text\"\n  (onChange)=\"onChange($event)\"\n  margin=\"medium\"\n  required=\"true\"\n>\n</dxc-textarea>\n\n<h3>Invalid</h3>\n<dxc-textarea\n  label=\"Textarea label\"\n  [value]=\"inputValue\"\n  assistiveText=\"assistive text\"\n  (onChange)=\"onChange($event)\"\n  margin=\"medium\"\n  invalid=\"true\"\n>\n</dxc-textarea>\n\n<h3>Uncontrolled</h3>\n<dxc-textarea\n    label=\"Textarea label\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n    (onBlur)=\"onBlur($event)\"\n    margin=\"medium\">\n</dxc-textarea>\n\n<h3>Controlled</h3>\n<dxc-textarea\n    label=\"Textarea label\"\n    [value]=\"inputValue\"\n    assistiveText=\"assistive text\"\n    (onChange)=\"onChange($event)\"\n    (onBlur)=\"onBlur($event)\"\n    margin=\"medium\">\n</dxc-textarea>";
      /***/
    },

    /***/
    "uSpx":
    /*!**************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/date/date-info.component.html ***!
      \**************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function uSpx(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "  <div className=\"test-case\" id=\"uncontrolled\">\n    <h4>Uncontrolled Date</h4>\n    <dxc-date\n      label=\"uncontrolled label\"\n      format=\"yyyy-mm-dd\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onUncontrolledChange($event)\"\n      margin=\"large\"\n    ></dxc-date>\n  </div>\n  <div className=\"test-case\" id=\"assistive-text-date\">\n    <h4>With assistive text</h4>\n    <dxc-date\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      format=\"MM/DD/YYYY\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"large\"\n      size=\"fillParent\"\n    ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"invalid-date\">\n    <h4>Invalid date</h4>\n    <dxc-date\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      [invalid]=\"isInvalidDate\"\n    ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"without-label-date\">\n    <h4>Without label</h4>\n    <dxc-date\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      size=\"large\"\n      margin=\"large\"\n      [invalid]=\"isInvalidDate\"\n    ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"without-assistive-text-label-date\">\n    <h4>Without assistive text and label</h4>\n    <dxc-date [value]=\"inputValue\" (onChange)=\"onChange($event)\" ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"light-theme\">\n    <h4>Light theme</h4>\n    <dxc-date\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n    ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"disabled-date\">\n    <h4>Disabled input</h4>\n    <dxc-date\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      disabled=\"true\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n    ></dxc-date>\n  </div>\n\n  <div className=\"test-case\" id=\"required-date-with-value\">\n    <h4>Required date with value</h4>\n    <dxc-date\n      label=\"Input label\"\n      [value]=\"inputValue\"\n      required=\"true\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"medium\"\n    ></dxc-date>\n  </div>\n  <div className=\"test-case\" id=\"required-date-without-value\">\n    <h4>Required date without value</h4>\n    <dxc-date\n      label=\"Input label\"\n      required=\"true\"\n      assistiveText=\"assistive text\"\n      (onChange)=\"onChange($event)\"\n      margin=\"medium\"\n    ></dxc-date>\n  </div>\n  <div>\n    <div className=\"test-case\" id=\"max-size-oneline-with-value\">\n      <h5>Label Max size oneline with value</h5>\n      <dxc-date\n        label=\"Input label 123456789012\"\n        [value]=\"inputValue\"\n        (onChange)=\"onChange($event)\"\n      ></dxc-date>\n    </div>\n    <div className=\"test-case\" id=\"min-size-multiline-with-value\">\n      <h5>Min size multiline with value</h5>\n      <dxc-date\n        label=\"Input label 1234567890123\"\n        [value]=\"inputValue\"\n        (onChange)=\"onChange($event)\"\n      ></dxc-date>\n    </div>\n    <div className=\"test-case\" id=\"max-size-oneline-without-value\">\n      <h5>Label Max size oneline with value</h5>\n      <dxc-date label=\"Input label 123456789012\" (onChange)=\"onChange($event)\" ></dxc-date>\n    </div>\n    <div className=\"test-case\" id=\"min-size-multiline-without-value\">\n      <h5>Min size multiline with value</h5>\n      <dxc-date label=\"Input label 1234567890123\" (onChange)=\"onChange($event)\" ></dxc-date>\n    </div>\n    <div className=\"test-case\" id=\"min-size-oneline-assistiveText\">\n      <h5>Min size oneline assistive text</h5>\n      <dxc-date\n        label=\"Label\"\n        [value]=\"inputValue\"\n        assistiveText=\"Assistive test 12345678901234 56789012\"\n        (onChange)=\"onChange($event)\"\n      ></dxc-date>\n    </div>\n    <div className=\"test-case\" id=\"min-size-multiline-assistiveText\">\n      <h5>Min size multiline assistive text</h5>\n      <dxc-date\n        label=\"Label\"\n        [value]=\"inputValue\"\n        assistiveText=\"Assistive test 12345678901234 567890123\"\n        (onChange)=\"onChange($event)\"\n      ></dxc-date>\n    </div>\n\n    <div>\n      <h4>Sizes</h4>\n      <div className=\"test-case\" id=\"medium-size\">\n        <h5>Medium size</h5>\n        <dxc-date\n          label=\"Label\"\n          ([value])=\"inputValue\"\n          assistiveText=\"assistive text\"\n          size=\"medium\"\n          (onChange)=\"onChange($event)\"\n        ></dxc-date>\n      </div>\n      <div className=\"test-case\" id=\"large-size\">\n        <h5>Large size</h5>\n        <dxc-date\n          label=\"Label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          size=\"large\"\n          (onChange)=\"onChange($event)\"\n        ></dxc-date>\n      </div>\n      <div className=\"test-case\" id=\"fillParent-size\">\n        <h5>FillParent size</h5>\n        <dxc-date\n          label=\"Label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          size=\"fillParent\"\n          (onChange)=\"onChange($event)\"\n        ></dxc-date>\n      </div>\n    </div>\n\n    <div>\n      <h4>Margins</h4>\n      <div className=\"test-case\" id=\"xxsmall-margin\">\n        <h5>xxsmall margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"xxsmall\"\n        ></dxc-date>\n      </div>\n\n      <div className=\"test-case\" id=\"xsmall-margin\">\n        <h5>xsmall margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"xsmall\"\n        ></dxc-date>\n      </div>\n\n      <div className=\"test-case\" id=\"small-margin\">\n        <h5>Small margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"small\"\n        ></dxc-date>\n      </div>\n\n      <div className=\"test-case\" id=\"large-margin\">\n        <h5>Large margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"large\"\n        ></dxc-date>\n      </div>\n\n      <div className=\"test-case\" id=\"xlarge-margin\">\n        <h5>xlarge margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"xlarge\"\n        ></dxc-date>\n      </div>\n\n      <div className=\"test-case\" id=\"xxlarge-margin\">\n        <h5>xxlarge margin</h5>\n        <dxc-date\n          label=\"Input label\"\n          [value]=\"inputValue\"\n          assistiveText=\"assistive text\"\n          (onChange)=\"onChange($event)\"\n          margin=\"xxlarge\"\n        ></dxc-date>\n      </div>\n    </div>\n  </div>\n";
      /***/
    },

    /***/
    "uaw7":
    /*!*******************************************************!*\
      !*** ./src/app/pages/dialog/dialog-info.component.ts ***!
      \*******************************************************/

    /*! exports provided: DialogInfoComponent */

    /***/
    function uaw7(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "DialogInfoComponent", function () {
        return DialogInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_dialog_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./dialog-info.component.html */
      "OX1d");
      /* harmony import */


      var _dialog_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./dialog-info.component.scss */
      "UITQ");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var DialogInfoComponent = /*#__PURE__*/function () {
        function DialogInfoComponent() {
          _classCallCheck(this, DialogInfoComponent);

          this.visible1 = false;
          this.visible2 = false;
          this.visible3 = false;
          this.padding = {
            top: "xxlarge",
            right: "xxlarge",
            bottom: "xxlarge",
            left: "xxlarge"
          };
        }

        _createClass(DialogInfoComponent, [{
          key: "openDialog1",
          value: function openDialog1() {
            this.visible1 = !this.visible1;
          }
        }, {
          key: "openDialog2",
          value: function openDialog2() {
            this.visible2 = !this.visible2;
          }
        }, {
          key: "openDialog3",
          value: function openDialog3() {
            this.visible3 = !this.visible3;
          }
        }]);

        return DialogInfoComponent;
      }();

      DialogInfoComponent.ctorParameters = function () {
        return [];
      };

      DialogInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'dialog-info',
        template: _raw_loader_dialog_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_dialog_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], DialogInfoComponent);
      /***/
    },

    /***/
    "uhiN":
    /*!**********************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/dropdown/dropdown-info.component.html ***!
      \**********************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function uhiN(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <!-- <h3>Sizes</h3> -->\n  <dxc-dropdown\n    label=\"Medium\"\n    size=\"medium\"\n    margin=\"small\"\n    iconPosition=\"after\"\n    (onSelectOption)=\"selected($event)\"\n  >\n    <dxc-dropdown-icon>\n      <svg\n        xmlns=\"http://www.w3.org/2000/svg\"\n        width=\"24\"\n        height=\"24\"\n        viewBox=\"0 0 24 24\"\n      >\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n        <path\n          d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n        />\n      </svg>\n    </dxc-dropdown-icon>\n    <dxc-dropdown-option label=\"testing label 1\" value=\"1\">\n      <dxc-dropdown-icon>\n        <svg\n          xmlns=\"http://www.w3.org/2000/svg\"\n          width=\"24\"\n          height=\"24\"\n          viewBox=\"0 0 24 24\"\n        >\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\n          <path\n            d=\"M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z\"\n          />\n        </svg>\n      </dxc-dropdown-icon>\n    </dxc-dropdown-option>\n    <dxc-dropdown-option\n      label=\"testing label 2\"\n      value=\"2\"\n    ></dxc-dropdown-option>\n    <dxc-dropdown-option\n      label=\"testing label 3\"\n      value=\"3\"\n    ></dxc-dropdown-option>\n  </dxc-dropdown>\n  <div>\n    <dxc-dropdown label=\"\" margin=\"small\" label=\"Test\">\n      <dxc-dropdown-option\n        label=\"testing label 2\"\n        value=\"1\"\n      ></dxc-dropdown-option>\n      <dxc-dropdown-option\n        label=\"testing label 3\"\n        value=\"1\"\n      ></dxc-dropdown-option>\n    </dxc-dropdown>\n  </div>\n  <!-- <div>\n    <dxc-dropdown\n      label=\"Medium\"\n      [options]=\"optionsWithoutIcon\"\n      size=\"medium\"\n      margin=\"small\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Large\"\n      [options]=\"optionsWithoutIcon\"\n      size=\"large\"\n      margin=\"small\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Fit Content\"\n      [options]=\"optionsWithoutIcon\"\n      size=\"fitContent\"\n      margin=\"small\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Fill Parent\"\n      [options]=\"optionsWithoutIcon\"\n      size=\"fillParent\"\n      margin=\"small\"\n    ></dxc-dropdown>\n  </div>\n  <h3>Margin</h3>\n  <div>\n    <dxc-dropdown\n      label=\"xxSmall margin\"\n      margin=\"xxsmall\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"xSmall margin\"\n      margin=\"xsmall\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Small margin\"\n      margin=\"small\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Medium margin\"\n      margin=\"medium\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"Large margin\"\n      margin=\"large\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"xLarge margin\"\n      margin=\"xlarge\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <dxc-dropdown\n      label=\"xxLarge margin\"\n      margin=\"xxlarge\"\n      [options]=\"optionsWithoutIcon\"\n    ></dxc-dropdown>\n  </div>\n  <div>\n    <h3>Basic dropdown and label sizes</h3>\n    <div>\n      <dxc-dropdown\n        label=\"Basic Dropdown\"\n        margin=\"small\"\n        [options]=\"optionsWithoutIcon\"\n      ></dxc-dropdown>\n    </div>\n    <div>\n      <dxc-dropdown\n        label=\"Dropdown without caret\"\n        margin=\"small\"\n        [options]=\"optionsWithoutIcon\"\n        [caretHidden]=\"false\"\n      ></dxc-dropdown>\n    </div>\n  </div>\n  <h3>Basic</h3>\n  <dxc-dropdown\n    label=\"Light\"\n    [options]=\"optionsWithoutIcon\"\n    size=\"medium\"\n  ></dxc-dropdown>\n  <h3>Large</h3>\n  <dxc-dropdown\n    label=\"Light\"\n    [options]=\"optionsWithoutIcon\"\n    size=\"large\"\n  ></dxc-dropdown>\n\n  <h3>fitContent</h3>\n  <dxc-dropdown\n    label=\"Lightgfasdfa asf asdf\"\n    [options]=\"optionsWithoutIcon\"\n    size=\"fitContent\"\n  ></dxc-dropdown>\n  <h3>fillContent</h3>\n  <dxc-dropdown\n    label=\"Lightgfasdfa asf asdf\"\n    [options]=\"optionsWithoutIcon\"\n    size=\"fillContent\"\n  ></dxc-dropdown> -->\n</div>\n";
      /***/
    },

    /***/
    "uob8":
    /*!****************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/radio/radio-info.component.html ***!
      \****************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function uob8(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div className=\"test-case\" id=\"uncontrolled\">\n  <h4>Uncontrolled Radio</h4>\n  <dxc-radio\n    label=\"radio\"\n    (onChange)=\"onUncontrolledChange($event)\"\n  ></dxc-radio>\n</div>\n\n<div className=\"test-case\" id=\"label-before\">\n  <h4>Label before</h4>\n  <dxc-radio\n    label=\"Radio\"\n    labelPosition=\"before\"\n    [checked]=\"checked\"\n    (onChange)=\"onChange($event)\"\n  ></dxc-radio>\n</div>\n\n<div className=\"test-case\" id=\"label-after\">\n  <h4>Label after</h4>\n  <dxc-radio label=\"Radio\" (onChange)=\"onChange()\" ></dxc-radio>\n</div> \n\n<div className=\"test-case\" id=\"color-checked\">\n  <h4>Color checked radio</h4>\n  <dxc-radio label=\"Radio\" checked=\"{{true}}\" (onChange)=\"onChange()\" ></dxc-radio>\n</div>\n\n<div className=\"test-case\" id=\"color-unchecked\">\n  <h4>Color unchecked radio</h4>\n  <dxc-radio label=\"Radio\" [checked]=\"checked\" (onChange)=\"onChange()\" ></dxc-radio>\n</div>\n\n<div className=\"test-case\" id=\"disabled-radio\">\n  <h4>Disabled Radio</h4>\n  <dxc-radio\n    label=\"Radio\"\n    disabled=\"{{true}}\"\n    [checked]=\"checked\"\n    (onChange)=\"onChange()\"\n  ></dxc-radio>\n</div>\n\n<div className=\"test-case\" id=\"required-radio\">\n  <h4>Required radio</h4>\n  <dxc-radio\n    label=\"Radio\"\n    required=\"{{true}}\"\n    [checked]=\"checked\"\n    (onChange)=\"onChange()\"\n  ></dxc-radio>\n</div>\n\n<div>\n  <h4>Sizes</h4>\n  <div className=\"test-case\" id=\"small-size-single-line\">\n    <h5>Small size - Label max size single line</h5>\n    <dxc-radio\n      label=\"Small si\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"small\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"small-size-multi-line\">\n    <h5>Small size - Label min size multi line</h5>\n    <dxc-radio\n      label=\"Small siz\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"small\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"medium-size-single-line\">\n    <h5>Medium size - Label max size single line</h5>\n    <dxc-radio\n      label=\"Medium size example la\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"medium\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"medium-size-multi-line\">\n    <h5>Medium size - Label min size multi line</h5>\n    <dxc-radio\n      label=\"Medium size example lab\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"medium\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"large-size-single-line\">\n    <h5>Large size - Label max size single line</h5>\n    <dxc-radio\n      label=\"Large size example label radio radio radio radio radi\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"large\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"large-size-multi-line\">\n    <h5>Large size - Label min size multi line</h5>\n    <dxc-radio\n      label=\"Large size example label radio radio radio radio radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"large\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size-single-line\">\n    <h5>FillParent size - Label max size single line</h5>\n    <dxc-radio\n      label=\"FillParent size example label radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio rad\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"fillParent\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"fillParent-size-multi-line\">\n    <h5>FillParent size - Label min size multi line</h5>\n    <dxc-radio\n      label=\"FillParent size example label radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radi\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"fillParent\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"fitContent-size-single-line\">\n    <h5>FitContent size - Label max size single line</h5>\n    <dxc-radio\n      label=\"FitContent size example label radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio ra\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"fitContent\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"fitContent-size-multi-line\">\n    <h5>FitContent size - Label min size multi line</h5>\n    <dxc-radio\n      label=\"FitContent size example label radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio radio rad\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      size=\"fitContent\"\n    ></dxc-radio>\n  </div>\n</div>\n\n<div>\n  <h4>Margins</h4>\n  <div className=\"test-case\" id=\"xxsmall-margin\">\n    <h5>xxsmall margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"xxsmall\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"xsmall-margin\">\n    <h5>xsmall margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"xxsmall\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"small-margin\">\n    <h5>Small margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"small\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"medium-margin\">\n    <h5>Medium margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"medium\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"large-margin\">\n    <h5>Large margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"large\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"xlarge-margin\">\n    <h5>xlarge margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"xlarge\"\n    ></dxc-radio>\n  </div>\n  <div className=\"test-case\" id=\"xxlarge-margin\">\n    <h5>xxlarge margin</h5>\n    <dxc-radio\n      label=\"Radio\"\n      required=\"{{true}}\"\n      [checked]=\"checked\"\n      (onChange)=\"onChange()\"\n      margin=\"xxlarge\"\n    ></dxc-radio>\n  </div>\n";
      /***/
    },

    /***/
    "vFgz":
    /*!*********************************************************!*\
      !*** ./src/app/pages/heading/heading-info.component.ts ***!
      \*********************************************************/

    /*! exports provided: HeadingInfoComponent */

    /***/
    function vFgz(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "HeadingInfoComponent", function () {
        return HeadingInfoComponent;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _raw_loader_heading_info_component_html__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! raw-loader!./heading-info.component.html */
      "4Vzt");
      /* harmony import */


      var _heading_info_component_scss__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./heading-info.component.scss */
      "XMEc");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! @angular/core */
      "EM62");

      var HeadingInfoComponent = /*#__PURE__*/function () {
        function HeadingInfoComponent() {
          _classCallCheck(this, HeadingInfoComponent);
        }

        _createClass(HeadingInfoComponent, [{
          key: "ngOnInit",
          value: function ngOnInit() {}
        }]);

        return HeadingInfoComponent;
      }();

      HeadingInfoComponent.ctorParameters = function () {
        return [];
      };

      HeadingInfoComponent = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_3__["Component"])({
        selector: 'heading-info',
        template: _raw_loader_heading_info_component_html__WEBPACK_IMPORTED_MODULE_1__["default"],
        styles: [_heading_info_component_scss__WEBPACK_IMPORTED_MODULE_2__["default"]]
      }), Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__metadata"])("design:paramtypes", [])], HeadingInfoComponent);
      /***/
    },

    /***/
    "vWt+":
    /*!**************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/link/link-info.component.html ***!
      \**************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function vWt(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n  <div>\n    <h4>Default Link</h4>\n    <div className=\"test-case\" id=\"default-link\">\n      <p>\n        This is a text with a <dxc-link href=\"#\" text=\"Link\"></dxc-link> to\n        another page.\n      </p>\n    </div>\n  </div>\n  <div>\n    <h4>Not Underlined Link</h4>\n    <div className=\"test-case\" id=\"not-underlined-link\">\n      <p>\n        This is a text with a\n        <dxc-link href=\"#\" [underlined]=\"!underlined\" text=\"Link\"></dxc-link> to\n        another page.\n      </p>\n    </div>\n  </div>\n  <div>\n    <h4>Default inherited color Link with NewWindow</h4>\n    <div className=\"test-case\" id=\"inherited-color-link\">\n      <dxc-link\n        href=\"#\"\n        [inheritColor]=\"inheritColor\"\n        [newWindow]=\"newWindow\"\n        text=\"Link\"\n      >\n      </dxc-link>\n    </div>\n  </div>\n  <div>\n    <h4>Not Underline colored Link</h4>\n    <div className=\"test-case\" id=\"not-underlined-colored-link\">\n      <dxc-link\n        href=\"#\"\n        [underlined]=\"!underlined\"\n        [inheritColor]=\"inheritColor\"\n        text=\"Link\"\n      >\n      </dxc-link>\n    </div>\n  </div>\n  <div>\n    <h4>Margin</h4>\n    <div className=\"test-case\" id=\"margin-xxsmall\">\n      <dxc-link href=\"#\" margin=\"xxsmall\" text=\"Margin xxsmall\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-xsmall\">\n      <dxc-link href=\"#\" margin=\"xsmall\" text=\"Margin xsmall\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-small\">\n      <dxc-link href=\"#\" margin=\"small\" text=\"Margin small\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-medium\">\n      <dxc-link href=\"#\" margin=\"medium\" text=\"Margin medium\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-large\">\n      <dxc-link href=\"#\" margin=\"large\" text=\"Margin large\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-xlarge\">\n      <dxc-link href=\"#\" margin=\"xlarge\" text=\"Margin xlarge\"> </dxc-link>\n    </div>\n    <div className=\"test-case\" id=\"margin-xxlarge\">\n      <dxc-link href=\"#\" margin=\"xxlarge\" text=\"Margin xxlarge\"> </dxc-link>\n    </div>\n  </div>\n  <div>\n    <h4>Icons</h4>\n    <div className=\"test-case\" id=\"icon-after\">\n      <p>\n        This is a text with an\n        <dxc-link\n          href=\"#\"\n          iconPosition=\"after\"\n          iconSrc=\"./assets/images/home.svg\"\n          text=\"Icon after\"\n        >\n        </dxc-link>\n        the link.\n      </p>\n    </div>\n    <div className=\"test-case\" id=\"icon-before\">\n      <p>\n        This is a text with an\n        <dxc-link\n          href=\"#\"\n          iconPosition=\"before\"\n          [inheritColor]=\"inheritColor\"\n          [underlined]=\"!underlined\"\n          text=\"Icon before\"\n        >\n          <dxc-link-icon>\n            <svg\n              version=\"1.1\"\n              id=\"Capa_1\"\n              xmlns=\"http://www.w3.org/2000/svg\"\n              xmlns:xlink=\"http://www.w3.org/1999/xlink\"\n              x=\"0px\"\n              y=\"0px\"\n              width=\"438.536px\"\n              height=\"438.536px\"\n              viewBox=\"0 0 438.536 438.536\"\n              style=\"enable-background: new 0 0 438.536 438.536\"\n              xml:space=\"preserve\"\n              fill=\"#FFFFFF\"\n            >\n              <g>\n                <path\n                  d=\"M414.41,24.123C398.333,8.042,378.963,0,356.315,0H82.228C59.58,0,40.21,8.042,24.126,24.123\n                    C8.045,40.207,0.003,59.576,0.003,82.225v274.084c0,22.647,8.042,42.018,24.123,58.102c16.084,16.084,35.454,24.126,58.102,24.126\n                    h274.084c22.648,0,42.018-8.042,58.095-24.126c16.084-16.084,24.126-35.454,24.126-58.102V82.225\n                    C438.532,59.576,430.49,40.204,414.41,24.123z M133.618,367.157H67.666V169.016h65.952V367.157z M127.626,132.332\n                    c-6.851,6.567-15.893,9.851-27.124,9.851h-0.288c-10.848,0-19.648-3.284-26.407-9.851c-6.76-6.567-10.138-14.703-10.138-24.41\n                    c0-9.897,3.476-18.083,10.421-24.556c6.95-6.471,15.942-9.708,26.98-9.708c11.039,0,19.89,3.237,26.553,9.708\n                    c6.661,6.473,10.088,14.659,10.277,24.556C137.899,117.625,134.477,125.761,127.626,132.332z M370.873,367.157h-65.952v-105.92\n                    c0-29.879-11.036-44.823-33.116-44.823c-8.374,0-15.42,2.331-21.128,6.995c-5.715,4.661-9.996,10.324-12.847,16.991\n                    c-1.335,3.422-1.999,8.75-1.999,15.981v110.775h-65.952c0.571-119.529,0.571-185.579,0-198.142h65.952v27.974\n                    c13.867-21.681,33.558-32.544,59.101-32.544c22.84,0,41.21,7.52,55.104,22.554c13.895,15.037,20.841,37.214,20.841,66.519v113.64\n                    H370.873z\"\n                />\n              </g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n              <g></g>\n            </svg>\n          </dxc-link-icon>\n        </dxc-link>\n        the link.\n      </p>\n    </div>\n  </div>\n  <div>\n    <h4>Disabled</h4>\n    <div className=\"test-case\" id=\"disabled-ligth\">\n      <dxc-link\n        href=\"#\"\n        [underlined]=\"underlined\"\n        [disabled]=\"disabled\"\n        text=\"Disabled link\"\n      >\n      </dxc-link>\n    </div>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "vY5A":
    /*!***************************************!*\
      !*** ./src/app/app-routing.module.ts ***!
      \***************************************/

    /*! exports provided: AppRoutingModule */

    /***/
    function vY5A(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony export (binding) */


      __webpack_require__.d(__webpack_exports__, "AppRoutingModule", function () {
        return AppRoutingModule;
      });
      /* harmony import */


      var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! tslib */
      "D57K");
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _angular_router__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! @angular/router */
      "sEIs");
      /* harmony import */


      var _components__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! ./components */
      "ePd2");

      var routes = [];

      _components__WEBPACK_IMPORTED_MODULE_3__["Components"].map(function (pages) {
        routes.push({
          path: pages.route,
          component: pages.component
        });
      });

      var AppRoutingModule = function AppRoutingModule() {
        _classCallCheck(this, AppRoutingModule);
      };

      AppRoutingModule = Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([Object(_angular_core__WEBPACK_IMPORTED_MODULE_1__["NgModule"])({
        imports: [_angular_router__WEBPACK_IMPORTED_MODULE_2__["RouterModule"].forRoot(routes)],
        exports: [_angular_router__WEBPACK_IMPORTED_MODULE_2__["RouterModule"]]
      })], AppRoutingModule);
      /***/
    },

    /***/
    "vrpa":
    /*!****************************************************************!*\
      !*** ./src/app/pages/inputText/text-input-info.component.scss ***!
      \****************************************************************/

    /*! exports provided: default */

    /***/
    function vrpa(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "div.dark {\n  background: var(--black, black);\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvcGFnZXMvaW5wdXRUZXh0L3RleHQtaW5wdXQtaW5mby5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNFLCtCQUFBO0FBQ0YiLCJmaWxlIjoicHJvamVjdHMvZHhjLW5neC1jZGstZXhhbXBsZXMvc3JjL2FwcC9wYWdlcy9pbnB1dFRleHQvdGV4dC1pbnB1dC1pbmZvLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiZGl2LmRhcmsge1xuICBiYWNrZ3JvdW5kOiB2YXIoLS1ibGFjaywgYmxhY2spO1xufSJdfQ== */";
      /***/
    },

    /***/
    "xQFK":
    /*!******************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/footer/footer-info.component.html ***!
      \******************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function xQFK(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<h4>Without content - Normal links and social</h4>\n<div className=\"test-case\" id=\"without-content-normal-links\">\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.\"\n    [bottomLinks]=\"bottom\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n  ></dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Max-custom-content-horizontal\">\n  <h4>Custom content horizontal</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.\"\n    [bottomLinks]=\"bottom\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n    logoSrc=\"./assets/images/dxcassure_logo_wht.png\"\n  >\n    <div>\n      <div style=\"margin-left: 35px\">\n        <p>Services</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Analytics</li>\n          <li>Application Services</li>\n          <li>Business Process Services</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Industries</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Healthcare</li>\n          <li>Life Sciences</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>About us</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Company Overview</li>\n          <li>Our Mission & Values</li>\n          <li>Our History</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n    </div>\n  </dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Max-custom-content\">\n  <h4>Custom content vertical</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.\"\n    [bottomLinks]=\"bottom\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n    logoSrc=\"./assets/images/dxcassure_logo_wht.png\"\n  >\n    <div className=\"test-case\" id=\"Max-custom-content-vertical\">\n      <div style=\"margin-left: 35px\">\n        <p>Services</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Analytics</li>\n          <li>Application Services</li>\n          <li>Business Process Services</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Industries</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Healthcare</li>\n          <li>Life Sciences</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>About us</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>Company Overview</li>\n          <li>Our Mission & Values</li>\n          <li>Our History</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n      <div style=\"margin-left: 35px\">\n        <p>Insights</p>\n        <ul style=\"list-style-type: none; padding-left: 0px\">\n          <li>THRIVE: Thought Leadership</li>\n          <li>Case Studies</li>\n          <li>Blogs</li>\n        </ul>\n      </div>\n    </div>\n  </dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Max-bottom-links\">\n  <h4>Bottom Links</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.\"\n    [bottomLinks]=\"bottomLarge\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n  ></dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Max-size-oneline-copyright\">\n  <h4>Copyright max size oneline</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.blablabla bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla\"\n    [bottomLinks]=\"bottomLarge\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n  ></dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Min-size-multiline-copyright\">\n  <h4>Copyright min size multiline</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.blablabla bla bla bla bla bla bla bla bla bla bla bla bla bla bla bla1\"\n    [bottomLinks]=\"bottomLarge\"\n    [socialLinks]=\"social\"\n    margin=\"large\"\n  ></dxc-footer>\n</div>\n<div className=\"test-case\" id=\"Min-size-oneline-social\">\n  <h4>Min size social oneline</h4>\n  <dxc-footer\n    copyright=\"© DXC Technology 2019. All rights reserved.\"\n    [bottomLinks]=\"bottom\"\n    [socialLinks]=\"socialLarge\"\n    margin=\"large\"\n  ></dxc-footer>\n</div>\n";
      /***/
    },

    /***/
    "xYZN":
    /*!*********************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/app.component.html ***!
      \*********************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function xYZN(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n<div class=\"body-container\" theme>\n  <div class=\"sidenav\">\n    <div class=\"sidenav-title\">Angular Components</div>\n    <div class=\"sidenav-links\">\n      <div *ngFor=\"let component of components; index as i\" class=\"nav-item\">\n        <a [routerLink]=\"component.route\">{{ component.name }}</a>\n      </div>\n    </div>\n    \n  </div>\n  <div class=\"container-content\">\n    <router-outlet></router-outlet>\n  </div>\n</div>\n";
      /***/
    },

    /***/
    "y3+U":
    /*!****************************************************************************************************************************************************************************!*\
      !*** C:/Project/AssureClaimsDev/AssureClaimsDev/ngx-assureapp/halstack-angular-master/node_modules/raw-loader/dist/cjs.js!./src/app/pages/table/table-info.component.html ***!
      \****************************************************************************************************************************************************************************/

    /*! exports provided: default */

    /***/
    function y3U(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "<div>\n    <h4>Margins</h4>\n    <div className=\"test-case\" id=\"xxsmall-margin\">\n      <h5>xxsmall margin</h5>\n      <dxc-table margin=\"xxsmall\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"xsmall-margin\">\n      <h5>xsmall margin</h5>\n      <dxc-table margin=\"xsmall\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"small-margin\">\n      <h5>Small margin</h5>\n      <dxc-table margin=\"small\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"medium-margin\">\n      <h5>Medium margin</h5>\n      <dxc-table margin=\"medium\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"large-margin\">\n      <h5>Large margin</h5>\n      <dxc-table margin=\"large\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"xlarge-margin\">\n      <h5>xlarge margin</h5>\n      <dxc-table margin=\"xlarge\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n    <div className=\"test-case\" id=\"xxlarge-margin\">\n      <h5>xxlarge margin</h5>\n      <dxc-table margin=\"xxlarge\">\n        <tr>\n          <th>Name</th>\n          <th>Default</th>\n          <th>Description</th>\n        </tr>\n        <tr>\n          <td>checked: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio is selected. If undefined the component will\n            be uncontrolled and the value will be managed internally by the\n            component.\n          </td>\n        </tr>\n        <tr>\n          <td>value: any</td>\n          <td></td>\n          <td>\n            Will be passed to the value attribute of the html input element.\n            When inside a form, this value will be only submitted if the\n            radio is checked.\n          </td>\n        </tr>\n        <tr>\n          <td>label: string</td>\n          <td></td>\n          <td>Text to be placed next to the radio.</td>\n        </tr>\n        <tr>\n          <td>labelPosition: 'before' | 'after'</td>\n          <td>\n            <code>'before'</code>\n          </td>\n          <td>\n            Whether the label should appear after or before the radio.\n          </td>\n        </tr>\n        <tr>\n          <td>name: string</td>\n          <td></td>\n          <td>Name attribute of the input element.</td>\n        </tr>\n        <tr>\n          <td>disabled: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>If true, the component will be disabled.</td>\n        </tr>\n        <tr>\n          <td>required: boolean</td>\n          <td>\n            <code>false</code>\n          </td>\n          <td>\n            If true, the radio will change its appearence, showing that the\n            value is required.\n          </td>\n        </tr>\n        <tr>\n          <td>onChange: function</td>\n          <td></td>\n          <td>\n            This function will be called when the user clicks the radio. The\n            new value will be passed as a parameter.\n          </td>\n        </tr>\n        <tr>\n          <td>margin: string | object</td>\n          <td></td>\n          <td>\n            Size of the margin to be applied to the component ('xxsmall' |\n            'xsmall' | 'small' | 'medium' | 'large' | 'xlarge' | 'xxlarge').\n            You can pass an object with 'top', 'bottom', 'left' and 'right'\n            properties in order to specify different margin sizes.\n          </td>\n        </tr>\n        <tr>\n          <td>size: string | object</td>\n          <td>\n            <code>\"medium\"</code>\n          </td>\n          <td>\n            Size of the component ('small' | 'medium' | 'large' |\n            'fillParent' | 'fitContent').\n          </td>\n        </tr>\n      </dxc-table>\n    </div>\n  </div>";
      /***/
    },

    /***/
    "ynWL":
    /*!************************************!*\
      !*** ./src/app/app.component.scss ***!
      \************************************/

    /*! exports provided: default */

    /***/
    function ynWL(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "header {\n  background-color: black;\n  display: flex;\n  padding: 5px 20px;\n}\nheader .header-logo {\n  height: 40px;\n  margin: 15px 0px;\n}\n.body-container {\n  display: flex;\n  min-height: 100vh;\n  background: #efefef;\n}\n.body-container .sidenav {\n  background: black;\n  color: white;\n  display: flex;\n  padding: 20px 30px 20px 20px;\n  flex-direction: column;\n}\n.body-container .sidenav .sidenav-title {\n  font-weight: bold;\n  font-size: 20px;\n  margin: 10px 0px 30px 0px;\n}\n.body-container .sidenav .sidenav-links {\n  padding: 20px;\n}\n.body-container .sidenav .sidenav-links .nav-item {\n  margin-bottom: 5px;\n  padding-left: 0px;\n  border-left: 0px;\n}\n.body-container .sidenav .sidenav-links .nav-item a {\n  font-weight: normal;\n  font-size: 14px;\n  color: white;\n  text-decoration: none;\n}\n.body-container .sidenav .sidenav-links .nav-item.active {\n  margin-bottom: 5px;\n  padding-left: 3px;\n  border-left: 5px solid #ffed00;\n}\n.body-container .sidenav .sidenav-links .nav-item.active a {\n  font-weight: bold;\n}\n.body-container .container-content {\n  margin: 50px;\n  background: white;\n  flex-grow: 1;\n  border: 1px dashed #cccccc;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbInByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvYXBwLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0ksdUJBQUE7RUFDQSxhQUFBO0VBQ0EsaUJBQUE7QUFDSjtBQUFJO0VBQ0ksWUFBQTtFQUNBLGdCQUFBO0FBRVI7QUFFQTtFQUNJLGFBQUE7RUFDQSxpQkFBQTtFQUNBLG1CQUFBO0FBQ0o7QUFDSTtFQUNJLGlCQUFBO0VBQ0EsWUFBQTtFQUNBLGFBQUE7RUFDQSw0QkFBQTtFQUNBLHNCQUFBO0FBQ1I7QUFDUTtFQUNJLGlCQUFBO0VBQ0EsZUFBQTtFQUNBLHlCQUFBO0FBQ1o7QUFFUTtFQUNJLGFBQUE7QUFBWjtBQUNZO0VBQ0ksa0JBQUE7RUFDQSxpQkFBQTtFQUNBLGdCQUFBO0FBQ2hCO0FBQWdCO0VBQ0ksbUJBQUE7RUFDQSxlQUFBO0VBQ0EsWUFBQTtFQUNBLHFCQUFBO0FBRXBCO0FBQWdCO0VBQ0ksa0JBQUE7RUFDQSxpQkFBQTtFQUNBLDhCQUFBO0FBRXBCO0FBRG9CO0VBQ0ksaUJBQUE7QUFHeEI7QUFJSTtFQUNJLFlBQUE7RUFDQSxpQkFBQTtFQUlBLFlBQUE7RUFDQSwwQkFBQTtBQUZSIiwiZmlsZSI6InByb2plY3RzL2R4Yy1uZ3gtY2RrLWV4YW1wbGVzL3NyYy9hcHAvYXBwLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiaGVhZGVyICB7XG4gICAgYmFja2dyb3VuZC1jb2xvcjogYmxhY2s7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBwYWRkaW5nOiA1cHggMjBweDtcbiAgICAuaGVhZGVyLWxvZ28ge1xuICAgICAgICBoZWlnaHQ6IDQwcHg7XG4gICAgICAgIG1hcmdpbjogMTVweCAwcHg7XG4gICAgfVxufVxuXG4uYm9keS1jb250YWluZXIge1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgbWluLWhlaWdodDogMTAwdmg7XG4gICAgYmFja2dyb3VuZDogI2VmZWZlZjtcblxuICAgIC5zaWRlbmF2IHtcbiAgICAgICAgYmFja2dyb3VuZDogYmxhY2s7XG4gICAgICAgIGNvbG9yOiB3aGl0ZTtcbiAgICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgICAgcGFkZGluZzogMjBweCAzMHB4IDIwcHggMjBweDtcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcblxuICAgICAgICAuc2lkZW5hdi10aXRsZSB7XG4gICAgICAgICAgICBmb250LXdlaWdodDogYm9sZDtcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMjBweDtcbiAgICAgICAgICAgIG1hcmdpbjogMTBweCAwcHggMzBweCAwcHg7XG4gICAgICAgICAgICBcbiAgICAgICAgfVxuICAgICAgICAuc2lkZW5hdi1saW5rcyB7XG4gICAgICAgICAgICBwYWRkaW5nOiAyMHB4O1xuICAgICAgICAgICAgLm5hdi1pdGVtIHtcbiAgICAgICAgICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XG4gICAgICAgICAgICAgICAgcGFkZGluZy1sZWZ0OiAwcHg7XG4gICAgICAgICAgICAgICAgYm9yZGVyLWxlZnQ6IDBweDtcbiAgICAgICAgICAgICAgICBhIHtcbiAgICAgICAgICAgICAgICAgICAgZm9udC13ZWlnaHQ6IG5vcm1hbDtcbiAgICAgICAgICAgICAgICAgICAgZm9udC1zaXplOiAxNHB4O1xuICAgICAgICAgICAgICAgICAgICBjb2xvcjogd2hpdGU7XG4gICAgICAgICAgICAgICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcbiAgICAgICAgICAgICAgICB9XG4gICAgICAgICAgICAgICAgJi5hY3RpdmUge1xuICAgICAgICAgICAgICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XG4gICAgICAgICAgICAgICAgICAgIHBhZGRpbmctbGVmdDogM3B4O1xuICAgICAgICAgICAgICAgICAgICBib3JkZXItbGVmdDogNXB4IHNvbGlkIHJnYigyNTUsIDIzNywgMCk7XG4gICAgICAgICAgICAgICAgICAgIGEge1xuICAgICAgICAgICAgICAgICAgICAgICAgZm9udC13ZWlnaHQ6IGJvbGQ7XG4gICAgICAgICAgICAgICAgICAgIH1cbiAgICAgICAgICAgICAgICB9XG4gICAgICAgICAgICB9XG4gICAgICAgIH1cbiAgICB9XG5cbiAgICAuY29udGFpbmVyLWNvbnRlbnQge1xuICAgICAgICBtYXJnaW46IDUwcHg7XG4gICAgICAgIGJhY2tncm91bmQ6IHdoaXRlO1xuICAgICAgICAtd2Via2l0LWJveC1mbGV4OiAxO1xuICAgICAgICAtd2Via2l0LWZsZXgtZ3JvdzogMTtcbiAgICAgICAgLW1zLWZsZXgtcG9zaXRpdmU6IDE7XG4gICAgICAgIGZsZXgtZ3JvdzogMTtcbiAgICAgICAgYm9yZGVyOiAxcHggZGFzaGVkICNjY2NjY2M7XG4gICAgfVxufSJdfQ== */";
      /***/
    },

    /***/
    "zUnb":
    /*!*********************!*\
      !*** ./src/main.ts ***!
      \*********************/

    /*! no exports provided */

    /***/
    function zUnb(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony import */


      var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(
      /*! @angular/core */
      "EM62");
      /* harmony import */


      var _angular_platform_browser_dynamic__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(
      /*! @angular/platform-browser-dynamic */
      "kl+l");
      /* harmony import */


      var _app_app_module__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(
      /*! ./app/app.module */
      "ZAI4");
      /* harmony import */


      var _environments_environment__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(
      /*! ./environments/environment */
      "AytR");

      if (_environments_environment__WEBPACK_IMPORTED_MODULE_3__["environment"].production) {
        Object(_angular_core__WEBPACK_IMPORTED_MODULE_0__["enableProdMode"])();
      }

      Object(_angular_platform_browser_dynamic__WEBPACK_IMPORTED_MODULE_1__["platformBrowserDynamic"])().bootstrapModule(_app_app_module__WEBPACK_IMPORTED_MODULE_2__["AppModule"])["catch"](function (err) {
        return console.error(err);
      });
      /***/
    },

    /***/
    "zn8P":
    /*!******************************************************!*\
      !*** ./$$_lazy_route_resource lazy namespace object ***!
      \******************************************************/

    /*! no static exports found */

    /***/
    function zn8P(module, exports) {
      function webpackEmptyAsyncContext(req) {
        // Here Promise.resolve().then() is used instead of new Promise() to prevent
        // uncaught exception popping up in devtools
        return Promise.resolve().then(function () {
          var e = new Error("Cannot find module '" + req + "'");
          e.code = 'MODULE_NOT_FOUND';
          throw e;
        });
      }

      webpackEmptyAsyncContext.keys = function () {
        return [];
      };

      webpackEmptyAsyncContext.resolve = webpackEmptyAsyncContext;
      module.exports = webpackEmptyAsyncContext;
      webpackEmptyAsyncContext.id = "zn8P";
      /***/
    },

    /***/
    "zp7c":
    /*!***********************************************************!*\
      !*** ./src/app/pages/sidenav/sidenav-info.component.scss ***!
      \***********************************************************/

    /*! exports provided: default */

    /***/
    function zp7c(module, __webpack_exports__, __webpack_require__) {
      "use strict";

      __webpack_require__.r(__webpack_exports__);
      /* harmony default export */


      __webpack_exports__["default"] = "\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJwcm9qZWN0cy9keGMtbmd4LWNkay1leGFtcGxlcy9zcmMvYXBwL3BhZ2VzL3NpZGVuYXYvc2lkZW5hdi1pbmZvLmNvbXBvbmVudC5zY3NzIn0= */";
      /***/
    }
  }, [[0, "runtime", "vendor"]]]);
})();
//# sourceMappingURL=main-es5.js.map