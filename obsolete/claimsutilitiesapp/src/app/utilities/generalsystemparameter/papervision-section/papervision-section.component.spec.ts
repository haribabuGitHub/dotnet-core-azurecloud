import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PapervisionSectionComponent } from './papervision-section.component';

describe('PapervisionSectionComponent', () => {
  let component: PapervisionSectionComponent;
  let fixture: ComponentFixture<PapervisionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PapervisionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PapervisionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
