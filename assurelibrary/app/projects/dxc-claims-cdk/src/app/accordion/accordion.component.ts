import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'dxc-claims-accordion1',
  templateUrl: './accordion.component.html',
  styleUrls: ['./accordion.component.scss']
})
export class AccordionComponent implements OnInit, OnChanges {
  public claimsForm: FormGroup;
  constructor(private fb: FormBuilder) { }

  @Input('id') accordionId: string;
  @Input('isexpanded') isExpanded: boolean = false;
  @Input() label: string;
  @Input() disabled: boolean = false;
  @Input() margin: string;
  @Input() padding: string;
  @Input() theme: string;
  @Input('iconsrc') iconSrc: string;
  @Input('iconpostion') iconPosition: string;
  @Input('assistivetext') assistiveText: string;

  @Output() onClick: EventEmitter<any> = new EventEmitter<any>();

  ngOnInit() {
    this.claimsForm = this.fb.group({ claim_number: [''] })
  }

  ngOnChanges() {
    // this.cdr.detectChanges();
  }

  onAccordionClick(event) {
    this.onClick.emit(event);
  }

}
