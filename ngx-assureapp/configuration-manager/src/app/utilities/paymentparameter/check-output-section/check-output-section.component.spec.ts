import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckOutputSectionComponent } from './check-output-section.component';

describe('CheckOutputSectionComponent', () => {
  let component: CheckOutputSectionComponent;
  let fixture: ComponentFixture<CheckOutputSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CheckOutputSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CheckOutputSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
