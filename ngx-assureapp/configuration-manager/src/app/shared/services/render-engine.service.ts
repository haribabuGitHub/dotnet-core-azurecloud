import { Injectable } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import * as _ from 'lodash';
import { EventsService } from '../services/events.service';

@Injectable({
  providedIn: 'root'
})
export class RenderEngineService {

  claimsForm: FormGroup;
  constructor(private fb: FormBuilder, private eventsService: EventsService) { }

  createForm(models: any, view: any, formGroup: FormGroup) {
    //this.claimsForm = this.fb.group(models);
    let form = formGroup;
    if (formGroup == null) {
      form = this.fb.group({});
    }
    this.claimsForm = this.buildForm(models, view, form);
    return this.claimsForm;
  }

  updateForm(models: any, view: any, formGroup: FormGroup) {
    if (formGroup != null && models != null) {
      //if (childFormGroup == null || childFormGroup == '') {
      // Object.keys(models).forEach((value, index, array) => {
      //   if (formGroup.controls[value] == null) {
      //     formGroup.addControl(value, new FormControl([models[index]]));
      //   }
      // });
      this.buildForm(models, view, formGroup);
      //   }
      //   else {
      //     Object.keys(models).forEach((value, index, array) => {
      //       if ((formGroup.controls[childFormGroup] as FormGroup).controls[value] == null) {
      //         (formGroup.controls[childFormGroup] as FormGroup).addControl(value, new FormControl([models[index]]));
      //       }
      //     });
      //   }
    }
  }

  validationInit(view: any, formGroup: FormGroup) {
    if (view != null && formGroup != null) {
      let validateControls = _.chain(view)
        .chain('group')
        .flatMap('section')
        .flatMap('Controls')
        .flatMap('displaycolumn')
        .flatMap('row')
        .value().filter(x => (x != null && x.required == "true"));

      validateControls.forEach(element => {
        if (formGroup.contains(element.name)) {
          formGroup.controls[element.name].setValidators(Validators.required);
        }
      });
    }
  }

  private buildForm(model: any, view: any, formGroup: FormGroup) {
    if (view != null) {
      let controls = _.chain(view)
        .chain('group')
        .flatMap('section')
        .flatMap('Controls')
        .flatMap('displaycolumn')
        .flatMap('row')
        .value().filter(x => (x != null && x.type != null));

      controls.forEach(element => {
        if (element.ref != null) {
          let refs = element.ref.split(".");
          let refLength = refs == null ? 0 : refs.length;
          switch (refLength) {
            case 1:
              switch (refs[0]) {
                case '=':
                case 'message':
                case 'space':
                  if (!formGroup.contains(element.name)) {
                    formGroup.addControl(element.name, new FormControl(model[element.name]));
                    if (element.required == true) {
                      formGroup.controls[element.name].setValidators(Validators.required);
                    }
                  }
                  break;
                case "supplementals":
                case "jurisdictionals":
                case "acord":
                case "admtable":
                  if (!formGroup.contains(refs[0])) {
                    formGroup.addControl(refs[0], new FormGroup({}));
                  }
                  if ((formGroup.controls[refs[0]] as FormGroup).controls[element.suppindex] == null) {
                    (formGroup.controls[refs[0]] as FormGroup).addControl(element.suppindex, new FormControl(model[refs[0]][element.suppindex]));
                    if (element.required == true) {
                      (formGroup.controls[refs[0]] as FormGroup).controls[element.suppindex].setValidators(Validators.required);
                    }
                  }
                  break;
                default:
                  if (!formGroup.contains(refs[0])) {
                    formGroup.addControl(refs[0], new FormGroup({}));
                  }
                  if ((formGroup.controls[refs[0]] as FormGroup).controls[element.name] == null) {
                    (formGroup.controls[refs[0]] as FormGroup).addControl(element.name, new FormControl(model[refs[0]][element.name]));
                    if (element.required == true) {
                      (formGroup.controls[refs[0]] as FormGroup).controls[element.name].setValidators(Validators.required);
                    }
                  }
                  break;
              }
              break;
            case 2:
              if (!formGroup.contains(refs[0])) {
                formGroup.addControl(refs[0], new FormGroup({}));
              }

              if (!(formGroup.controls[refs[0]] as FormGroup).contains(refs[1])) {
                (formGroup.controls[refs[0]] as FormGroup).addControl(refs[1], new FormGroup({}));
              }

              if (((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).controls[element.name] == null) {
                ((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).addControl(element.name, new FormControl(model[refs[0]][refs[1][element.name]]));
                if (element.required == true) {
                  ((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).controls[element.name].setValidators(Validators.required);
                }
              }
              // Need to implement
              break;
            case 3:
              if (!formGroup.contains(refs[0])) {
                formGroup.addControl(refs[0], new FormGroup({}));
              }

              if (!(formGroup.controls[refs[0]] as FormGroup).contains(refs[1])) {
                (formGroup.controls[refs[0]] as FormGroup).addControl(refs[1], new FormGroup({}));
              }

              if (!((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).contains(refs[2])) {
                ((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).addControl(refs[2], new FormGroup({}));
              }

              if ((((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).controls[refs[2]] as FormGroup).controls[element.name] == null) {
                (((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).controls[refs[2]] as FormGroup).addControl(element.name, new FormControl(model[refs[0]][refs[1][refs[2]][element.name]]));
                if (element.required == true) {
                  (((formGroup.controls[refs[0]] as FormGroup).controls[refs[1]] as FormGroup).controls[refs[2]] as FormGroup).controls[element.name].setValidators(Validators.required);
                }
              }

              break;
          }
        }
      });

      return formGroup;
    }
  }
}
