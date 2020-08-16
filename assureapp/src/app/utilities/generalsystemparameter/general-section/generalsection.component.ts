import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';

@Component({
  selector: 'app-generalsection',
  templateUrl: './generalsection.component.html',
  styleUrls: ['./generalsection.component.scss']
})
export class GeneralsectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  finHistoryEvalListOption: any;
  constructor(private helper: GeneralsystemparameterService) { }


  ngOnInit() {

  }
  
    onChange = (name, value) => {
		  value = parseInt(value);
  
      this.parentFormGroup.get(name).setValue(value);
   
	}
	
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.finHistoryEvalListOption = this.helper.finHistoryEvalListOption;
    }
  }
}
