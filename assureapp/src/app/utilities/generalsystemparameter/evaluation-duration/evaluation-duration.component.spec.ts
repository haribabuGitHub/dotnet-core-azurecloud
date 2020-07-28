import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EvaluationDurationComponent } from './evaluation-duration.component';

describe('EvaluationDurationComponent', () => {
  let component: EvaluationDurationComponent;
  let fixture: ComponentFixture<EvaluationDurationComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EvaluationDurationComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EvaluationDurationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
