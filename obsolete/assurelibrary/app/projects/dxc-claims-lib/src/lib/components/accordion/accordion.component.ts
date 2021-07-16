import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from '@angular/core';

@Component({
  selector: 'dxc-claims-accordion',
  templateUrl: './accordion.component.html',
  styleUrls: ['./accordion.component.scss']
})
export class AccordionComponent implements OnInit, OnChanges {

  constructor() { }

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
    // this.cdr.detectChanges();
  }

  ngOnChanges() {
    // this.cdr.detectChanges();
  }

  onAccordionClick(event) {
    this.onClick.emit(event);
  }

}
