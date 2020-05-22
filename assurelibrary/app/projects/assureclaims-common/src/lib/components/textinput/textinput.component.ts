import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'assureclaims-common-textinput',
  templateUrl: './textinput.component.html',
  styleUrls: ['./textinput.component.scss']
})
export class TextinputComponent implements OnInit {
  @Input() parent: FormGroup;

  @Input() public prefix: string;
  @Input() public suffix: string;
  @Input() public prefixIconSrc: string;
  @Input() public suffixIconSrc: string;

  @Input() public theme = 'light';
  @Input() public disabled = false;
  @Input() public required = false;
  @Input() public multiline = false;
  @Input() public invalid = false;

  @Input() public label: string;
  @Input() public assistiveText: string;
  @Input() public name: string;
  @Input() public value: string;
  @Input() public margin: any;
  @Input() public size: string;

  @Output() public onClickSuffix: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onClickPrefix: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onChange: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onBlur: EventEmitter<any> = new EventEmitter<any>();

  constructor() { }

  ngOnInit() {
  }

  onChanges = (value) => {
    this.onChange.emit(value);
  }

  onClickPrefixs = () => {
    this.onClickPrefix.emit();
  }

  onClickSuffixs = () => {
    this.onClickSuffix.emit();
  }

  onBlurs = (value) => {
    this.onBlur.emit(value);
  }
  get invalidDetect() {
    return (
      this.parent
      .get('name').hasError('required') && this.parent.get('name').touched
    );
  }
}
