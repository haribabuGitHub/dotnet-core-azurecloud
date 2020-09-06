import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MediainterfaceSectionComponent } from './mediainterface-section.component';

describe('MediainterfaceSectionComponent', () => {
  let component: MediainterfaceSectionComponent;
  let fixture: ComponentFixture<MediainterfaceSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MediainterfaceSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MediainterfaceSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
