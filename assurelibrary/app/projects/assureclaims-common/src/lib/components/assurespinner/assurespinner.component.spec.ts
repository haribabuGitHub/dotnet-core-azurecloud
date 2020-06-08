import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AssurespinnerComponent } from './assurespinner.component';

describe('AssurespinnerComponent', () => {
  let component: AssurespinnerComponent;
  let fixture: ComponentFixture<AssurespinnerComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AssurespinnerComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AssurespinnerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
