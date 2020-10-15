import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DiarySectionComponent } from './diary-section.component';

describe('DiarySectionComponent', () => {
  let component: DiarySectionComponent;
  let fixture: ComponentFixture<DiarySectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DiarySectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DiarySectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
