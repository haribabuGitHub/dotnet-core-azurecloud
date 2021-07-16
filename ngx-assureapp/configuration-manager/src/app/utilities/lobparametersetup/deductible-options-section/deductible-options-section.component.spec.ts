import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DeductibleOptionsSectionComponent } from './deductible-options-section.component';

describe('DeductibleOptionsSectionComponent', () => {
  let component: DeductibleOptionsSectionComponent;
  let fixture: ComponentFixture<DeductibleOptionsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DeductibleOptionsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DeductibleOptionsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
