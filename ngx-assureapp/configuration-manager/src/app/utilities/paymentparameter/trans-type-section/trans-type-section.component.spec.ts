import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TransTypeSectionComponent } from './trans-type-section.component';

describe('TransTypeSectionComponent', () => {
  let component: TransTypeSectionComponent;
  let fixture: ComponentFixture<TransTypeSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TransTypeSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TransTypeSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
