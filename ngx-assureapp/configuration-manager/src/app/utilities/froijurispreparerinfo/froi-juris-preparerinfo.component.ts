import { Component, OnInit, ElementRef, Renderer2, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, AbstractControl } from '@angular/forms';
import { delay, take } from 'rxjs/operators';
import { Subscription} from 'rxjs'
import { FroiJurisPreparerInfoService } from './helper.service';
import { MessageService, DxcResizeService, ConfigurationsetupService, DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';
import { ActivatedRoute } from '@angular/router';
const froiResourcePageId = 991;
const jurisResourcePageId = 992;
enum Tab {
  preparerinfos,
}

@Component({
  selector: 'app-froi-juris-preparerinfo',
  templateUrl: './froi-juris-preparerinfo.component.html',
  styleUrls: ['./froi-juris-preparerinfo.component.scss'],
  providers: [FroiJurisPreparerInfoService]
})

export class FroiJurisPreparerinfoComponent implements OnInit, OnDestroy {
  public claimsForm: FormGroup;
  resources: any; 
  currentSelectionSection: any;
  selectedSectionName = '';
  isFormDataLoaded = false;
  toolbarList: Array<any>;
  hideSection = false;
  size;
  tabList = Tab;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  isformValid = true;
  formName:string;
  apiRouteName:string;
  regionalFormats=[];
  pageId = 991;
  private resourceSubscription:Subscription;
  private getPreparerDataSubscription:Subscription;
  private savePreparerDataSubscription:Subscription;

  constructor(private fb: FormBuilder, private helper: FroiJurisPreparerInfoService, private messageService: MessageService,
    private resizeSvc: DxcResizeService, private config: ConfigurationsetupService,
    route: ActivatedRoute, private el: ElementRef) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x >= 2) {
          this.hideSection = false; 
        } else {
          this.hideSection = true;
        }
      });      
      this.formName = route.snapshot.routeConfig.data.formName;
  }

  ngOnInit() {   
    this.pageId = this.formName.toLowerCase() == 'juris' ? jurisResourcePageId : froiResourcePageId;
    this.resourceSubscription = this.helper.getResource(this.pageId).pipe(take(1)).subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
    });
    this.apiRouteName = this.formName.toLowerCase() == 'juris' ? 'jurispreparerinfo' : 'froipreparerinfo'; 
    this.toolbarList = [{ rel: 'SAVE', title: 'Save' }];
    this.claimsForm = this.helper.createFormBuilder();
    this.getPreparerDataSubscription = this.helper.getSettings(this.apiRouteName).pipe(take(1)).subscribe((response: any) => {
      if (response._options && response._options.links) {
        this.toolbarList = [];
        response._options.links.forEach(link => {
          this.toolbarList.push(link);
        });
      }
      
      this.helper.setFormBuilder(response);
      this.isFormDataLoaded = true
    });
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }
  searchClick = (value) => {
    this.searchTerm = value;
  }
  submit = (action) => {
    if (this.claimsForm.dirty) {
      if (this.claimsForm.invalid) {
        const controlKeys = Object.keys(this.claimsForm.controls);
        for (let i = 0; i < controlKeys.length; i++) {
          if (this.claimsForm.controls[controlKeys[i]].status !== 'VALID'
            && this.claimsForm.controls[controlKeys[i]].errors != null) {
            console.log(this.claimsForm.controls[controlKeys[i]]['options']);
            if (this.claimsForm.controls[controlKeys[i]].errors.required) {
              this.isformValid = false;
              this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', controlKeys[i]);
              return false;
              break;
            }
          }
        }
      }

      const setting = this.claimsForm.getRawValue();
      this.savePreparerDataSubscription = this.helper.save(setting, this.apiRouteName).pipe(take(1)).subscribe((response: any) => {
        if (response !== undefined && response !== null) {
              this.claimsForm.markAsPristine();
              this.claimsForm.markAsUntouched();
              this.messageService.Success(this.resources.saveSuccessMsg.description);
        }
      });
    }
  }
  
  phoneLostFocus = (controlName) =>{
    let formControl = this.claimsForm.controls[controlName];
    let objCtrl = this.el.nativeElement.querySelector("#" + controlName);
    if (formControl.value.length == 0)
        return false;

    var sReturn = this.helper.MaskPhone(formControl, this.regionalFormats);
    if (sReturn == false) {
      this.helper.PhoneInValidFormat(formControl, this.regionalFormats, this.messageService, this.config);
        objCtrl.focus();
        return false;
    }
    else {
      formControl.setValue(sReturn);
        return true;
    }
  }
  
  ngOnDestroy() {
    if(this.resourceSubscription != null)
      this.resourceSubscription.unsubscribe();
    if(this.getPreparerDataSubscription != null)
      this.getPreparerDataSubscription.unsubscribe();    
    if(this.savePreparerDataSubscription != null)
      this.savePreparerDataSubscription.unsubscribe();
  }
}
