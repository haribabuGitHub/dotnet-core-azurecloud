import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-generalsection',
  templateUrl: './generalsection.component.html',
  styleUrls: ['./generalsection.component.scss']
})
export class GeneralsectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  finHistoryEvalListOption: List<any>;
  isVisible = false;
  constructor(private helper: GeneralsystemparameterService) { }


  ngOnInit() {
    this.finHistoryEvalListOption = this.helper.finHistoryEvalListOption;
    if(this.parentFormGroup.get('isOracleDataBase').value) {
      this.isVisible = true;
    } else {
      this.isVisible = false;
    }
  }
 
    onChange = (name, value) => {
		   if(value !== '')
  {
	  value = parseInt(value);

  }
  
  
    if(value==='' || value < 1)
     {
      this.parentFormGroup.get(name).setValue(1);
     }
     
     else if (value > 2147483647)
     {

      this.parentFormGroup.get(name).setValue(2147483647);
     }
     else{

      this.parentFormGroup.get(name).setValue(value);
     }
  
      
   
	}
	
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.finHistoryEvalListOption = this.helper.finHistoryEvalListOption;
    }
    else

    {

      this.finHistoryEvalListOption = this.helper.finHistoryEvalListOption;
    }

    
  }
}
