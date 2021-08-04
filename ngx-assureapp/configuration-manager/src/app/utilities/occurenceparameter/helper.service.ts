import { Injectable } from '@angular/core';
import { List } from 'immutable';
import { IRequest, EMethod, baseResourcePath, ResourceRequestService, baseCodesPath, baseGridStatePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup } from '@angular/forms';
const occurenceParameterResourcePageId = 589;
const orgHierarchyIds = [1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012];

@Injectable()
export class OccurenceParameterService {
    private claimsForm: FormGroup;

    constructor(private _reqResource: ResourceRequestService,
        private fb: FormBuilder) { }

        createFormBuilder() {
            this.claimsForm = this.fb.group({

                facilityName: [''],
                facilityAddress: [''],
                address2: [''],
                city: [''],
                stateZip: [''],
                hcfaNumber: [''],
                contactPerson: [''],
                facilityPhone: [''],
                fallEventCategList: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
                medicationList: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
                sentinelList: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
                equipmentList: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
                _options: [],
                errors: []
            });
            return this.claimsForm;
        }

        setFormBuilder(value) {
            this.claimsForm.setValue(value);
        }

        getResource(): Observable<any> {
            const _request: IRequest = {
              url: baseResourcePath.replace('{pageid}', occurenceParameterResourcePageId.toString()),
              methodtype: EMethod.GET
            };
            return this._reqResource.multiLingualResource(_request);
        }

        getSettings(): Observable<any> {
            const _request: IRequest = {
                url: 'occurenceparameter/',
                methodtype: EMethod.GET
            };
            return this._reqResource.utilityResource(_request);
        }

        getSectionList(resource) {
            const sectionlist = List<any>([
                { name: 'facilityinfo', title: resource.subtabfacilityinfo.description },
                { name: 'eventconfig', title: resource.subtabeventconfig.description },
            ]);
            return sectionlist;
        }

        save(setting): Observable<any> {
        const _request: IRequest = {
          url: 'occurenceparameter/',
          methodtype: EMethod.PUT,
          body: setting
        };
        return this._reqResource.utilityResource(_request);
    }

    get CodeGridRequestURL() {
        const CodeGridRequestURL = baseCodesPath.replace('{codetable}', 'EVENT_CATEGORY');
        return CodeGridRequestURL;
      }

    get ResourceRequestURL() {
        const ResourceRequestURL = baseResourcePath;
        return ResourceRequestURL;
    }

    get BaseGridStateURL() {
        const BaseGridStatePath = baseGridStatePath;
        return BaseGridStatePath;
    }

    getCodesPath(href: string): string {
        return this._reqResource.createCodePath(href);
    }

    getResourcePath(href: string): string {
        return this._reqResource.createResourcePath(href);
    }

}
